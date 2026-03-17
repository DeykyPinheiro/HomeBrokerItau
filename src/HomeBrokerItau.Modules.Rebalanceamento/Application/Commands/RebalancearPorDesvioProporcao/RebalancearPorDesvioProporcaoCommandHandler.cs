using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Contracts.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using ICustodiaFilhoteRepository = HomeBrokerItau.Modules.Custodia.Application.Interfaces.ICustodiaFilhoteRepository;
using CustodiaFilhote = HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaFilhote;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Repositories;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Kafka;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorDesvioProporcao;

public class RebalancearPorDesvioProporcaoCommandHandler : IRequestHandler<RebalancearPorDesvioProporcaoCommand, Result<RebalanceamentoDesvioResultadoDto>>
{
    private readonly IClienteQueryRepository _clienteQueryRepository;
    private readonly ICestaRepository _cestaRepository;
    private readonly ICustodiaFilhoteRepository _custodiaFilhoteRepository;
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly IAnalisadorDesvioProporcaoService _analisadorDesvio;
    private readonly ICalculadoraIrVendaService _calculadoraIr;
    private readonly IRebalanceamentoDesvioRepository _rebalanceamentoDesvioRepository;
    private readonly IIrVendaProducer _irVendaProducer;
    private readonly ILogger<RebalancearPorDesvioProporcaoCommandHandler> _logger;

    public RebalancearPorDesvioProporcaoCommandHandler(
        IClienteQueryRepository clienteQueryRepository,
        ICestaRepository cestaRepository,
        ICustodiaFilhoteRepository custodiaFilhoteRepository,
        ICotacaoRepository cotacaoRepository,
        IAnalisadorDesvioProporcaoService analisadorDesvio,
        ICalculadoraIrVendaService calculadoraIr,
        IRebalanceamentoDesvioRepository rebalanceamentoDesvioRepository,
        IIrVendaProducer irVendaProducer,
        ILogger<RebalancearPorDesvioProporcaoCommandHandler> logger)
    {
        _clienteQueryRepository = clienteQueryRepository;
        _cestaRepository = cestaRepository;
        _custodiaFilhoteRepository = custodiaFilhoteRepository;
        _cotacaoRepository = cotacaoRepository;
        _analisadorDesvio = analisadorDesvio;
        _calculadoraIr = calculadoraIr;
        _rebalanceamentoDesvioRepository = rebalanceamentoDesvioRepository;
        _irVendaProducer = irVendaProducer;
        _logger = logger;
    }

    public async Task<Result<RebalanceamentoDesvioResultadoDto>> Handle(RebalancearPorDesvioProporcaoCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Iniciando rebalanceamento por desvio de proporção. Cliente: {ClienteId}, Limiar: {Limiar}%",
            request.ClienteId?.ToString() ?? "Todos", request.LimiarDesvioPercentual);

        // 1. Buscar cesta ativa vigente
        var cesta = await _cestaRepository.ObterCestaAtivaAsync(cancellationToken);
        if (cesta == null)
            return Result<RebalanceamentoDesvioResultadoDto>.Failure("Nenhuma cesta ativa encontrada");

        // 2. Buscar clientes
        List<ClienteInfo> clientes;
        if (request.ClienteId.HasValue)
        {
            var cliente = await _clienteQueryRepository.GetByIdAsync(request.ClienteId.Value, cancellationToken);
            if (cliente == null)
                return Result<RebalanceamentoDesvioResultadoDto>.Failure("Cliente não encontrado");
            clientes = new List<ClienteInfo> { new ClienteInfo(cliente.Id, cliente.Nome, cliente.Cpf) };
        }
        else
        {
            var clientesResult = await _clienteQueryRepository.ListarAtivosAsync(cancellationToken);
            clientes = clientesResult.Select(c => new ClienteInfo(c.Id, c.Nome, c.Cpf)).ToList();
        }

        _logger.LogInformation("Total de clientes ativos para análise: {TotalClientes}", clientes.Count);

        var clientesResultado = new List<ClienteComDesvioDto>();
        int totalRebalanceados = 0;
        int totalSemDesvio = 0;
        decimal valorTotalVendas = 0;
        decimal valorTotalCompras = 0;
        decimal valorTotalIr = 0;

        // 3. Para cada cliente
        foreach (var cliente in clientes)
        {
            _logger.LogInformation("Analisando carteira do cliente {ClienteId}", cliente.Id);

            try
            {
                var resultadoCliente = await ProcessarClienteAsync(
                    cliente, cesta, request, cancellationToken);

                clientesResultado.Add(resultadoCliente);

                if (resultadoCliente.FoiRebalanceado)
                {
                    totalRebalanceados++;
                    valorTotalVendas += resultadoCliente.Desvios
                        .Where(d => d.Status == "SOBRE_ALOCADO")
                        .Sum(d => d.ValorReal - d.ValorAlvo);
                }
                else
                {
                    totalSemDesvio++;
                }

                valorTotalIr += resultadoCliente.ValorIr;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar cliente {ClienteId}", cliente.Id);
            }
        }

        _logger.LogInformation(
            "Rebalanceamento por desvio concluído. Analisados: {Analisados}, Rebalanceados: {Rebalanceados}, Sem desvio: {SemDesvio}",
            clientes.Count, totalRebalanceados, totalSemDesvio);

        var resultado = new RebalanceamentoDesvioResultadoDto
        {
            TotalClientesAnalisados = clientes.Count,
            TotalClientesRebalanceados = totalRebalanceados,
            TotalClientesSemDesvio = totalSemDesvio,
            ValorTotalVendas = valorTotalVendas,
            ValorTotalCompras = valorTotalCompras,
            ValorTotalIr = valorTotalIr,
            Clientes = clientesResultado
        };

        return Result<RebalanceamentoDesvioResultadoDto>.Success(resultado);
    }

    private async Task<ClienteComDesvioDto> ProcessarClienteAsync(
        ClienteInfo cliente,
        Cesta cesta,
        RebalancearPorDesvioProporcaoCommand request,
        CancellationToken cancellationToken)
    {
        // a. Buscar carteira atual (custódia filhote)
        var custodia = await _custodiaFilhoteRepository.ObterPorClienteIdAsync(cliente.Id, cancellationToken);

        if (custodia == null || !custodia.Any())
        {
            _logger.LogInformation("Cliente {ClienteId} não possui carteira", cliente.Id);
            return new ClienteComDesvioDto
            {
                ClienteId = cliente.Id,
                NomeCliente = cliente.Nome,
                FoiRebalanceado = false,
                Motivo = "SEM_CARTEIRA",
                Desvios = Array.Empty<DesvioProporcaoDto>(),
                ValorIr = 0
            };
        }

        // b. Buscar cotações
        var cotacoes = await ObterCotacoesAsync(custodia, cancellationToken);

        // Converter custodia para PosicaoAtivo
        var posicoes = custodia.Select(c => new PosicaoAtivo
        {
            Ticker = c.Ticker,
            Quantidade = c.Quantidade,
            PrecoMedio = c.PrecoMedio
        }).ToList();

        // c. Analisar desvios
        var desvios = _analisadorDesvio.AnalisarDesvios(posicoes, cesta, cotacoes).ToList();

        _logger.LogInformation(
            "Desvios identificados para cliente {ClienteId}: {QuantidadeDesvios}",
            cliente.Id, desvios.Count);

        foreach (var desvio in desvios)
        {
            var status = desvio.EstaSobreAlocado ? "SOBRE_ALOCADO" : "SUB_ALOCADO";
            _logger.LogInformation(
                "Cliente {ClienteId} - Ativo {Ticker}: {Status} em {DiferencaPercentual:F2}%",
                cliente.Id, desvio.Ticker, status, desvio.DiferencaPercentual);
        }

        // d. Verificar se necessita rebalanceamento
        if (!_analisadorDesvio.NecessitaRebalanceamento(desvios, request.LimiarDesvioPercentual))
        {
            _logger.LogInformation("Cliente {ClienteId} - desvio dentro do limiar", cliente.Id);

            // Criar registro sem desvio
            var rebalanceamentoSemDesvio = RebalanceamentoPorDesvio.Criar(
                cliente.Id, request.DataReferencia, request.LimiarDesvioPercentual);
            rebalanceamentoSemDesvio.RegistrarDesvios(desvios, desvios.Sum(d => d.ValorReal));
            rebalanceamentoSemDesvio.MarcarSemDesvio();
            await _rebalanceamentoDesvioRepository.AdicionarAsync(rebalanceamentoSemDesvio, cancellationToken);

            return new ClienteComDesvioDto
            {
                ClienteId = cliente.Id,
                NomeCliente = cliente.Nome,
                FoiRebalanceado = false,
                Motivo = "DENTRO_DO_LIMIAR",
                Desvios = desvios.Select(d => MapearDesvioDto(d, request.LimiarDesvioPercentual)).ToList(),
                ValorIr = 0
            };
        }

        // e. Criar entidade de rebalanceamento
        var rebalanceamento = RebalanceamentoPorDesvio.Criar(
            cliente.Id, request.DataReferencia, request.LimiarDesvioPercentual);
        rebalanceamento.RegistrarDesvios(desvios, desvios.Sum(d => d.ValorReal));
        rebalanceamento.IniciarExecucao();
        await _rebalanceamentoDesvioRepository.AdicionarAsync(rebalanceamento, cancellationToken);

        // f. Identificar ativos sobre-alocados (vender)
        var sobreAlocados = _analisadorDesvio.IdentificarSobreAlocados(desvios, custodia).ToList();
        var valorVendas = sobreAlocados.Sum(s => s.ValorVenda);

        // g. Calcular IR sobre vendas
        var vendasRebalanceamento = sobreAlocados.Select(s => new VendaRebalanceamento
        {
            Ticker = s.Ticker,
            Quantidade = s.Quantidade,
            PrecoVenda = s.PrecoAtual,
            PrecoMedio = s.PrecoMedio
        }).ToList();

        var calculoIr = await _calculadoraIr.CalcularIrAsync(
            cliente.Id, vendasRebalanceamento, request.DataReferencia, cancellationToken);

        rebalanceamento.RegistrarIr(calculoIr.ValorIr);

        // h. Identificar ativos sub-alocados (comprar)
        var subAlocados = _analisadorDesvio.IdentificarSubAlocados(desvios, valorVendas, cotacoes).ToList();

        _logger.LogInformation(
            "Executando rebalanceamento para cliente {ClienteId}. Vendas: {QtdVendas}, Compras: {QtdCompras}",
            cliente.Id, sobreAlocados.Count, subAlocados.Count);

        // i. Executar vendas e compras
        rebalanceamento.ExecutarVendas(sobreAlocados);
        rebalanceamento.ExecutarCompras(subAlocados);

        // j. Atualizar custódia filhote
        await AtualizarCustodiaAsync(cliente.Id, sobreAlocados, subAlocados, cancellationToken);

        // k. Publicar IR no Kafka
        if (calculoIr.ValorIr > 0)
        {
            await _irVendaProducer.ProduceAsync(new IrVendaDto
            {
                ClienteId = cliente.Id,
                Cpf = cliente.Cpf,
                MesReferencia = request.DataReferencia.ToString("yyyy-MM"),
                TotalVendasMes = calculoIr.TotalVendasMes,
                LucroLiquido = calculoIr.LucroTotal,
                Aliquota = 0.20m,
                ValorIR = calculoIr.ValorIr,
                Detalhes = vendasRebalanceamento.Select(v => new IrVendaDetalheDto
                {
                    Ticker = v.Ticker,
                    Quantidade = v.Quantidade,
                    PrecoVenda = v.PrecoVenda,
                    PrecoMedio = v.PrecoMedio,
                    Lucro = v.Lucro
                }).ToList()
            }, cancellationToken);
        }

        // Concluir rebalanceamento
        rebalanceamento.ConcluirRebalanceamento();
        await _rebalanceamentoDesvioRepository.AtualizarAsync(rebalanceamento, cancellationToken);

        return new ClienteComDesvioDto
        {
            ClienteId = cliente.Id,
            NomeCliente = cliente.Nome,
            FoiRebalanceado = true,
            Motivo = "DESVIO_IDENTIFICADO",
            Desvios = desvios.Select(d => MapearDesvioDto(d, request.LimiarDesvioPercentual)).ToList(),
            ValorIr = calculoIr.ValorIr
        };
    }

    private async Task<CotacoesDto> ObterCotacoesAsync(IEnumerable<CustodiaFilhote> custodia, CancellationToken cancellationToken)
    {
        var precos = new Dictionary<string, decimal>();

        foreach (var item in custodia)
        {
            var cotacao = await _cotacaoRepository.ObterUltimaCotacaoPorTickerAsync(item.Ticker, cancellationToken);
            precos[item.Ticker.ToUpper()] = cotacao?.PrecoFechamento ?? 0;
        }

        return new CotacoesDto { Precos = precos };
    }

    private async Task AtualizarCustodiaAsync(
        long clienteId,
        IEnumerable<AtivoSobreAlocado> vendas,
        IEnumerable<AtivoSubAlocado> compras,
        CancellationToken cancellationToken)
    {
        // Implementar atualização da custodia filhote
        // - Reduzir quantidade das vendas
        // - Aumentar quantidade das compras (recalcular preço médio)
        await Task.CompletedTask;
    }

    private static DesvioProporcaoDto MapearDesvioDto(DesvioProporcao desvio, decimal limiar)
    {
        return new DesvioProporcaoDto
        {
            Ticker = desvio.Ticker,
            PercentualAlvo = desvio.PercentualAlvo,
            PercentualReal = desvio.PercentualReal,
            DiferencaPercentual = desvio.DiferencaPercentual,
            ValorAlvo = desvio.ValorAlvo,
            ValorReal = desvio.ValorReal,
            NecessitaRebalanceamento = desvio.NecessitaRebalanceamento(limiar),
            Status = desvio.EstaSobreAlocado ? "SOBRE_ALOCADO" : "SUB_ALOCADO"
        };
    }
}

public record ClienteInfo(long Id, string Nome, string Cpf);
