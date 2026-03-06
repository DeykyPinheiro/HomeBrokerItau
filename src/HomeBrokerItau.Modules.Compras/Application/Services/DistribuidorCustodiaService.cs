using Microsoft.Extensions.Logging;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;
using HomeBrokerItau.Modules.Compras.Infrastructure.Services;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public class DistribuidorCustodiaService : IDistribuidorCustodiaService
{
    private readonly ICustodiaFilhoteRepository _custodiaFilhoteRepository;
    private readonly ICustodiaMasterRepository _custodiaMasterRepository;
    private readonly ICalculadoraPrecoMedioService _calculadoraPrecoMedioService;
    private readonly IIrDedoDuroService _irDedoDuroService;
    private readonly ILogger<DistribuidorCustodiaService> _logger;

    public DistribuidorCustodiaService(
        ICustodiaFilhoteRepository custodiaFilhoteRepository,
        ICustodiaMasterRepository custodiaMasterRepository,
        ICalculadoraPrecoMedioService calculadoraPrecoMedioService,
        IIrDedoDuroService irDedoDuroService,
        ILogger<DistribuidorCustodiaService> logger)
    {
        _custodiaFilhoteRepository = custodiaFilhoteRepository;
        _custodiaMasterRepository = custodiaMasterRepository;
        _calculadoraPrecoMedioService = calculadoraPrecoMedioService;
        _irDedoDuroService = irDedoDuroService;
        _logger = logger;
    }

    public async Task<DistribuicaoResultadoDto> DistribuirAcoesAsync(
        IReadOnlyCollection<DistribuicaoCalculada> distribuicoes,
        IReadOnlyCollection<QuantidadeAtivoDto> quantidades,
        CancellationToken cancellationToken)
    {
        var residuos = new List<ResiduoAtivoDto>();
        var ativosProcessados = new HashSet<string>();
        var clientesAtendidos = new HashSet<long>();

        var distribuicoesPorAtivo = distribuicoes.GroupBy(d => d.Ticker);

        foreach (var grupoAtivo in distribuicoesPorAtivo)
        {
            var ticker = grupoAtivo.Key;
            var distribuicoesDoAtivo = grupoAtivo.ToList();

            var quantidadeInfo = quantidades.FirstOrDefault(q => q.Ticker == ticker);
            if (quantidadeInfo == null)
                continue;

            var quantidadeTotal = distribuicoesDoAtivo.First().QuantidadeTotalDisponivel;
            var quantidadeComprada = quantidadeInfo.QuantidadeCalculada;
            var saldoMaster = quantidadeInfo.SaldoMasterDisponivel;
            var precoUnitario = quantidadeInfo.Cotacao;

            _logger.LogInformation(
                "Distribuindo {Ticker}: {QuantidadeTotal} acoes (compradas: {Compradas}, saldo master: {Saldo})",
                ticker, quantidadeTotal, quantidadeComprada, saldoMaster);

            var residuo = distribuicoesDoAtivo.First().Residuo;

            foreach (var dist in distribuicoesDoAtivo)
            {
                if (dist.QuantidadeDistribuida == 0)
                    continue;

                await DistribuirParaClienteAsync(
                    dist.ClienteId,
                    ticker,
                    dist.QuantidadeDistribuida,
                    precoUnitario,
                    cancellationToken);

                // RN-054: Calcular e publicar IR dedo-duro para cada distribuição
                await _irDedoDuroService.ProcessarIrDistribuicaoAsync(
                    clienteId: dist.ClienteId,
                    ticker: ticker,
                    quantidade: dist.QuantidadeDistribuida,
                    precoUnitario: precoUnitario,
                    dataOperacao: DateTime.UtcNow,
                    cancellationToken: cancellationToken);

                clientesAtendidos.Add(dist.ClienteId);

                _logger.LogInformation(
                    "Cliente {ClienteId} recebeu {Quantidade} acoes de {Ticker} (proporcao: {Proporcao:P})",
                    dist.ClienteId, dist.QuantidadeDistribuida, ticker, dist.ProporcaoAplicada);
            }

            if (residuo > 0)
            {
                await _custodiaMasterRepository.AtualizarSaldoAsync(ticker, residuo, cancellationToken);
                residuos.Add(new ResiduoAtivoDto { Ticker = ticker, Quantidade = residuo });

                _logger.LogInformation(
                    "Residuo {Ticker}: {Residuo} acoes permanecem na custodia master",
                    ticker, residuo);
            }

            ativosProcessados.Add(ticker);
        }

        _logger.LogInformation(
            "Distribuicao concluida. Total de ativos distribuidos: {TotalAtivos}",
            ativosProcessados.Count);

        return new DistribuicaoResultadoDto
        {
            TotalAtivosDistribuidos = ativosProcessados.Count,
            TotalClientesAtendidos = clientesAtendidos.Count,
            Residuos = residuos.AsReadOnly()
        };
    }

    private async Task DistribuirParaClienteAsync(
        long clienteId,
        string ticker,
        int quantidadeDistribuida,
        decimal precoUnitarioCompra,
        CancellationToken cancellationToken)
    {
        var custodiaExistente = await _custodiaFilhoteRepository.ObterPorClienteETickerAsync(
            clienteId, ticker, cancellationToken);

        int quantidadeAnterior = 0;
        decimal precoMedioAnterior = 0;

        if (custodiaExistente != null)
        {
            quantidadeAnterior = (int)custodiaExistente.Quantidade;
            precoMedioAnterior = custodiaExistente.PrecoMedio;
        }

        var precoMedioNovo = _calculadoraPrecoMedioService.CalcularPrecoMedio(
            quantidadeAnterior,
            precoMedioAnterior,
            quantidadeDistribuida,
            precoUnitarioCompra);

        var quantidadeTotal = quantidadeAnterior + quantidadeDistribuida;

        if (custodiaExistente != null)
        {
            custodiaExistente.AtualizarQuantidade(quantidadeTotal, precoMedioNovo);
            await _custodiaFilhoteRepository.AtualizarAsync(custodiaExistente, cancellationToken);
        }
        else
        {
            var novaCustodia = new CustodiaFilhote(
                clienteId,
                ticker,
                quantidadeDistribuida,
                precoMedioNovo);

            await _custodiaFilhoteRepository.AdicionarAsync(novaCustodia, cancellationToken);
        }

        _logger.LogInformation(
            "Preco medio {Ticker} cliente {ClienteId}: {PrecoAnterior:C} -> {PrecoNovo:C}",
            ticker, clienteId, precoMedioAnterior, precoMedioNovo);
    }
}
