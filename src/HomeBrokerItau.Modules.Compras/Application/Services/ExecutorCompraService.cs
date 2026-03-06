using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Enums;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public class ExecutorCompraService : IExecutorCompraService
{
    private readonly ICotacaoProvider _cotacaoProvider;
    private readonly IResiduoCalculator _residuoCalculator;
    private readonly ISeparadorLoteService _separadorLoteService;
    private readonly ILogger<ExecutorCompraService> _logger;

    public ExecutorCompraService(
        ICotacaoProvider cotacaoProvider,
        IResiduoCalculator residuoCalculator,
        ISeparadorLoteService separadorLoteService,
        ILogger<ExecutorCompraService> logger)
    {
        _cotacaoProvider = cotacaoProvider;
        _residuoCalculator = residuoCalculator;
        _separadorLoteService = separadorLoteService;
        _logger = logger;
    }

    public async Task<ExecucaoCompraDto> ExecutarComprasAsync(
        ConsolidacaoCompraDto consolidacao,
        DateTime dataReferencia,
        CancellationToken cancellationToken)
    {
        var execucaoId = Guid.NewGuid();
        var ordens = new List<OrdemCompraDto>();
        decimal valorTotalExecutado = 0;

        _logger.LogInformation(
            "Iniciando execução de compras para {DataReferencia} - ExecucaoId: {ExecucaoId}",
            dataReferencia, execucaoId);

        foreach (var ativo in consolidacao.Ativos)
        {
            // 1. Buscar cotação via ICotacaoProvider (RN-027)
            var cotacao = await _cotacaoProvider.ObterCotacaoAsync(ativo.Ticker, cancellationToken);

            if (cotacao == null)
            {
                _logger.LogError(
                    "Cotação não disponível para {Ticker}. Pulando ativo.",
                    ativo.Ticker);
                continue;
            }

            _logger.LogInformation(
                "Cotação encontrada: {Ticker} = {Preco:C}",
                ativo.Ticker, cotacao.PrecoFechamento);

            // 2. Calcular quantidade (RN-028)
            var quantidadeCalculada = CalcularQuantidadeTruncada(
                ativo.ValorAlocado,
                cotacao.PrecoFechamento);

            // Verificar se valor alocado é menor que cotação mínima
            if (quantidadeCalculada == 0)
            {
                _logger.LogWarning(
                    "Valor alocado {ValorAlocado} menor que cotação mínima {Cotacao} para {Ticker}",
                    ativo.ValorAlocado,
                    cotacao.PrecoFechamento,
                    ativo.Ticker);
                continue;
            }

            // 3. Verificar saldo na custódia master (RN-029, RN-030)
            var saldoMaster = await _residuoCalculator.ObterSaldoMasterAsync(
                ativo.Ticker, cancellationToken);

            var saldoUtilizado = Math.Min(saldoMaster, quantidadeCalculada);
            var quantidadeFinalComprar = quantidadeCalculada - saldoUtilizado;

            _logger.LogInformation(
                "Quantidade calculada: {Ticker} = {Qtd} (saldo: {Saldo})",
                ativo.Ticker, quantidadeCalculada, saldoMaster);

            // 4. Separar lote/fracionário (RN-031, RN-032, RN-033)
            var separacao = _separadorLoteService.Separar(quantidadeFinalComprar, ativo.Ticker);

            _logger.LogInformation(
                "Ordens criadas: {Ticker} - Lote: {Lote}, Frac: {Frac}",
                ativo.Ticker, separacao.QuantidadeLotePadrao, separacao.QuantidadeFracionario);

            // 5. Criar ordens de compra
            if (separacao.QuantidadeLotePadrao > 0)
            {
                var valorLote = separacao.QuantidadeLotePadrao * cotacao.PrecoFechamento;
                ordens.Add(new OrdemCompraDto
                {
                    Ticker = separacao.TickerLotePadrao,
                    Quantidade = separacao.QuantidadeLotePadrao,
                    PrecoUnitario = cotacao.PrecoFechamento,
                    ValorTotal = valorLote,
                    TipoOrdem = TipoOrdem.LotePadrao
                });
                valorTotalExecutado += valorLote;
            }

            if (separacao.QuantidadeFracionario > 0)
            {
                var valorFracionario = separacao.QuantidadeFracionario * cotacao.PrecoFechamento;
                ordens.Add(new OrdemCompraDto
                {
                    Ticker = separacao.TickerFracionario,
                    Quantidade = separacao.QuantidadeFracionario,
                    PrecoUnitario = cotacao.PrecoFechamento,
                    ValorTotal = valorFracionario,
                    TipoOrdem = TipoOrdem.Fracionario
                });
                valorTotalExecutado += valorFracionario;
            }
        }

        _logger.LogInformation(
            "Execução concluída. Ordens: {Ordens}, Valor: {Valor:C}",
            ordens.Count, valorTotalExecutado);

        return new ExecucaoCompraDto
        {
            ExecucaoId = execucaoId,
            DataReferencia = dataReferencia,
            Ordens = ordens.AsReadOnly(),
            ValorTotalExecutado = valorTotalExecutado
        };
    }

    private static int CalcularQuantidadeTruncada(decimal valorAlocado, decimal cotacao)
    {
        if (cotacao <= 0)
            return 0;

        var quantidade = valorAlocado / cotacao;
        return (int)Math.Truncate(quantidade);
    }
}
