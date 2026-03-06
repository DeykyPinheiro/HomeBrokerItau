using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Custodia.Application.Interfaces;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Kafka;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Repositories;
using HomeBrokerItau.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using CustodiaFilhote = HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaFilhote;
using ICustodiaFilhoteRepository = HomeBrokerItau.Modules.Custodia.Application.Interfaces.ICustodiaFilhoteRepository;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;

public class RebalancearPorMudancaCestaCommandHandler : IRequestHandler<RebalancearPorMudancaCestaCommand, Result<RebalanceamentoResultadoDto>>
{
    private readonly ICestaRepository _cestaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly ICustodiaFilhoteRepository _custodiaFilhoteRepository;
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly ICalculadoraRebalanceamentoService _calculadoraRebalanceamento;
    private readonly ICalculadoraIrVendaService _calculadoraIr;
    private readonly IIrVendaProducer _irVendaProducer;
    private readonly IRebalanceamentoRepository _rebalanceamentoRepository;
    private readonly ILogger<RebalancearPorMudancaCestaCommandHandler> _logger;

    public RebalancearPorMudancaCestaCommandHandler(
        ICestaRepository cestaRepository,
        IClienteRepository clienteRepository,
        ICustodiaFilhoteRepository custodiaFilhoteRepository,
        ICotacaoRepository cotacaoRepository,
        ICalculadoraRebalanceamentoService calculadoraRebalanceamento,
        ICalculadoraIrVendaService calculadoraIr,
        IIrVendaProducer irVendaProducer,
        IRebalanceamentoRepository rebalanceamentoRepository,
        ILogger<RebalancearPorMudancaCestaCommandHandler> logger)
    {
        _cestaRepository = cestaRepository;
        _clienteRepository = clienteRepository;
        _custodiaFilhoteRepository = custodiaFilhoteRepository;
        _cotacaoRepository = cotacaoRepository;
        _calculadoraRebalanceamento = calculadoraRebalanceamento;
        _calculadoraIr = calculadoraIr;
        _irVendaProducer = irVendaProducer;
        _rebalanceamentoRepository = rebalanceamentoRepository;
        _logger = logger;
    }

    public async Task<Result<RebalanceamentoResultadoDto>> Handle(RebalancearPorMudancaCestaCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Iniciando rebalanceamento por mudança de cesta. Cesta anterior: {CestaAnteriorId}, Nova: {CestaNovaId}",
            request.CestaAnteriorId, request.CestaNovaId);

        // 1. Buscar cesta anterior e nova
        var cestaAnterior = await _cestaRepository.ObterPorIdAsync(request.CestaAnteriorId, cancellationToken);
        if (cestaAnterior == null)
            return Result<RebalanceamentoResultadoDto>.Failure("Cesta anterior não encontrada");

        var cestaNova = await _cestaRepository.ObterPorIdAsync(request.CestaNovaId, cancellationToken);
        if (cestaNova == null)
            return Result<RebalanceamentoResultadoDto>.Failure("Nova cesta não encontrada");

        // 2. Buscar todos os clientes ativos
        var clientes = await _clienteRepository.ListarPorStatusAsync("Ativo", 1, int.MaxValue, cancellationToken);
        var clientesAtivos = clientes.Where(c => c.Status.ToString() == "Ativo").ToList();

        _logger.LogInformation("Total de clientes ativos para rebalanceamento: {TotalClientes}", clientesAtivos.Count);

        // Criar entidade de rebalanceamento
        var rebalanceamento = RebalanceamentoCesta.Criar(request.CestaAnteriorId, request.CestaNovaId, request.DataRebalanceamento);
        rebalanceamento.IniciarExecucao();
        await _rebalanceamentoRepository.AdicionarAsync(rebalanceamento, cancellationToken);

        // Analisar mudança entre cestas
        var analise = _calculadoraRebalanceamento.AnalisarMudanca(cestaAnterior, cestaNova);

        var clientesResultado = new List<RebalanceamentoClienteDto>();
        var cotacoesCache = new Dictionary<string, decimal>();

        // 3. Para cada cliente
        foreach (var cliente in clientesAtivos)
        {
            _logger.LogInformation("Analisando carteira do cliente {ClienteId}", cliente.Id);

            try
            {
                // a. Buscar carteira atual (custódia filhote)
                var carteira = await ObterCarteiraClienteAsync(cliente.Id, cancellationToken);

                if (!carteira.Any())
                {
                    _logger.LogInformation("Cliente {ClienteId} não possui posições na carteira", cliente.Id);
                    continue;
                }

                // Buscar cotações
                var cotacoes = await ObterCotacoesAsync(carteira, cotacoesCache, cancellationToken);

                // b. Calcular vendas necessárias
                var vendas = _calculadoraRebalanceamento.CalcularVendas(carteira, analise, cotacoes).ToList();
                var valorVendas = vendas.Sum(v => v.ValorVenda);

                _logger.LogInformation(
                    "Vendas calculadas para cliente {ClienteId}: {QuantidadeVendas} vendas, total {ValorVendas:C}",
                    cliente.Id, vendas.Count, valorVendas);

                // d. Calcular IR sobre vendas (RN-057 a RN-062)
                var calculoIr = await _calculadoraIr.CalcularIrAsync(cliente.Id, vendas, request.DataRebalanceamento, cancellationToken);

                _logger.LogInformation(
                    "IR calculado para cliente {ClienteId}: {ValorIr:C} (Isento: {Isento})",
                    cliente.Id, calculoIr.ValorIr, calculoIr.Isento);

                // e. Calcular compras dos novos ativos
                var compras = _calculadoraRebalanceamento.CalcularCompras(valorVendas, analise, cotacoes).ToList();
                var valorCompras = compras.Sum(c => c.ValorCompra);

                _logger.LogInformation(
                    "Compras calculadas para cliente {ClienteId}: {QuantidadeCompras} compras, total {ValorCompras:C}",
                    cliente.Id, compras.Count, valorCompras);

                // f. Atualizar custódia filhote (vendas e compras)
                await AtualizarCustodiaAsync(cliente.Id, vendas, compras, cancellationToken);

                // g. Publicar IR no Kafka (se houver)
                if (calculoIr.ValorIr > 0)
                {
                    await _irVendaProducer.ProduceAsync(new IrVendaDto
                    {
                        ClienteId = cliente.Id,
                        Cpf = cliente.Cpf.Valor,
                        MesReferencia = request.DataRebalanceamento.ToString("yyyy-MM"),
                        TotalVendasMes = calculoIr.TotalVendasMes,
                        LucroLiquido = calculoIr.LucroTotal,
                        Aliquota = 0.20m,
                        ValorIR = calculoIr.ValorIr,
                        Detalhes = vendas.Select(v => new IrVendaDetalheDto
                        {
                            Ticker = v.Ticker,
                            Quantidade = v.Quantidade,
                            PrecoVenda = v.PrecoVenda,
                            PrecoMedio = v.PrecoMedio,
                            Lucro = v.Lucro
                        }).ToList()
                    }, cancellationToken);
                }

                // Registrar operação
                rebalanceamento.RegistrarOperacaoCliente(
                    cliente.Id,
                    cliente.Nome,
                    vendas,
                    compras,
                    calculoIr.ValorIr);

                clientesResultado.Add(new RebalanceamentoClienteDto
                {
                    ClienteId = cliente.Id,
                    NomeCliente = cliente.Nome,
                    Vendas = vendas.Select(v => new VendaClienteDto
                    {
                        Ticker = v.Ticker,
                        Quantidade = v.Quantidade,
                        PrecoVenda = v.PrecoVenda,
                        ValorTotal = v.ValorVenda,
                        Lucro = v.Lucro
                    }).ToList(),
                    Compras = compras.Select(c => new CompraClienteDto
                    {
                        Ticker = c.Ticker,
                        Quantidade = c.Quantidade,
                        PrecoCompra = c.PrecoCompra,
                        ValorTotal = c.ValorCompra
                    }).ToList(),
                    ValorIr = calculoIr.ValorIr
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar rebalanceamento para cliente {ClienteId}", cliente.Id);
            }
        }

        // Concluir rebalanceamento
        rebalanceamento.ConcluirRebalanceamento();
        await _rebalanceamentoRepository.AtualizarAsync(rebalanceamento, cancellationToken);

        _logger.LogInformation(
            "Rebalanceamento concluído. Clientes: {TotalClientes}, Vendas: {TotalVendas}, Compras: {TotalCompras}, IR: {TotalIr:C}",
            rebalanceamento.TotalClientesProcessados,
            rebalanceamento.TotalVendasRealizadas,
            rebalanceamento.TotalComprasRealizadas,
            rebalanceamento.ValorTotalIr);

        var resultado = new RebalanceamentoResultadoDto
        {
            RebalanceamentoId = rebalanceamento.Id,
            TotalClientesProcessados = rebalanceamento.TotalClientesProcessados,
            TotalVendasRealizadas = rebalanceamento.TotalVendasRealizadas,
            TotalComprasRealizadas = rebalanceamento.TotalComprasRealizadas,
            ValorTotalVendas = rebalanceamento.ValorTotalVendas,
            ValorTotalCompras = rebalanceamento.ValorTotalCompras,
            ValorTotalIr = rebalanceamento.ValorTotalIr,
            Clientes = clientesResultado
        };

        return Result<RebalanceamentoResultadoDto>.Success(resultado);
    }

    private async Task<IEnumerable<PosicaoAtivo>> ObterCarteiraClienteAsync(long clienteId, CancellationToken cancellationToken)
    {
        var custodia = await _custodiaFilhoteRepository.ObterPorClienteIdAsync(clienteId, cancellationToken);
        if (custodia == null)
            return Array.Empty<PosicaoAtivo>();

        // Adaptar conforme a estrutura real da custodia
        return Array.Empty<PosicaoAtivo>();
    }

    private async Task<CotacoesDto> ObterCotacoesAsync(IEnumerable<PosicaoAtivo> carteira, Dictionary<string, decimal> cache, CancellationToken cancellationToken)
    {
        var precos = new Dictionary<string, decimal>();

        foreach (var posicao in carteira)
        {
            if (!cache.ContainsKey(posicao.Ticker.ToUpper()))
            {
                var cotacao = await _cotacaoRepository.ObterUltimaCotacaoPorTickerAsync(posicao.Ticker, cancellationToken);
                cache[posicao.Ticker.ToUpper()] = cotacao?.PrecoFechamento ?? 0;
            }

            precos[posicao.Ticker.ToUpper()] = cache[posicao.Ticker.ToUpper()];
        }

        return new CotacoesDto { Precos = precos };
    }

    private async Task AtualizarCustodiaAsync(long clienteId, IEnumerable<VendaRebalanceamento> vendas, IEnumerable<CompraRebalanceamento> compras, CancellationToken cancellationToken)
    {
        var custodias = await _custodiaFilhoteRepository.ObterPorClienteIdAsync(clienteId, cancellationToken);
        var custodiaDict = custodias.ToDictionary(c => c.Ticker.ToUpper());

        foreach (var venda in vendas)
        {
            if (custodiaDict.TryGetValue(venda.Ticker.ToUpper(), out var custodia))
            {
                var novaQuantidade = custodia.Quantidade - venda.Quantidade;
                custodia.AtualizarQuantidade(novaQuantidade, custodia.PrecoMedio);
                await _custodiaFilhoteRepository.AtualizarAsync(custodia, cancellationToken);
            }
        }

        foreach (var compra in compras)
        {
            if (custodiaDict.TryGetValue(compra.Ticker.ToUpper(), out var custodia))
            {
                var novaQuantidade = custodia.Quantidade + compra.Quantidade;
                var novoPrecoMedio = ((custodia.Quantidade * custodia.PrecoMedio) + (compra.Quantidade * compra.PrecoCompra)) / novaQuantidade;
                custodia.AtualizarQuantidade(novaQuantidade, novoPrecoMedio);
                await _custodiaFilhoteRepository.AtualizarAsync(custodia, cancellationToken);
            }
        }
    }
}