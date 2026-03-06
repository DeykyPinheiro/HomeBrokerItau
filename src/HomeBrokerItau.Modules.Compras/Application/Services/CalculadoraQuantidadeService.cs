using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public class CalculadoraQuantidadeService : ICalculadoraQuantidadeService
{
    private readonly ICotacaoProvider _cotacaoProvider;
    private readonly IResiduoCalculator _residuoCalculator;
    private readonly ILogger<CalculadoraQuantidadeService> _logger;

    public CalculadoraQuantidadeService(
        ICotacaoProvider cotacaoProvider,
        IResiduoCalculator residuoCalculator,
        ILogger<CalculadoraQuantidadeService> logger)
    {
        _cotacaoProvider = cotacaoProvider;
        _residuoCalculator = residuoCalculator;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<QuantidadeAtivoDto>> CalcularQuantidadesAsync(
        ConsolidacaoCompraDto consolidacao,
        CancellationToken cancellationToken)
    {
        var tickers = consolidacao.Ativos.Select(a => a.Ticker).ToList();
        var cotacoes = await _cotacaoProvider.ObterCotacoesAsync(tickers, cancellationToken);

        var cotacoesPorTicker = cotacoes.ToDictionary(c => c.Ticker, StringComparer.OrdinalIgnoreCase);
        var tickersFaltantes = tickers.Where(t => !cotacoesPorTicker.ContainsKey(t)).ToList();

        if (tickersFaltantes.Any())
        {
            var mensagem = $"Cotações não encontradas para os tickers: {string.Join(", ", tickersFaltantes)}";
            _logger.LogError(mensagem);
            throw new InvalidOperationException(mensagem);
        }

        var resultados = new List<QuantidadeAtivoDto>();

        foreach (var ativo in consolidacao.Ativos)
        {
            var cotacao = cotacoesPorTicker[ativo.Ticker];
            var quantidadeCalculada = CalcularQuantidadeTruncada(ativo.ValorAlocado, cotacao.PrecoFechamento);

            _logger.LogInformation(
                "Quantidade calculada {Ticker}: {Quantidade} (truncado de {Valor}/{Cotacao})",
                ativo.Ticker,
                quantidadeCalculada,
                ativo.ValorAlocado,
                cotacao.PrecoFechamento);

            if (quantidadeCalculada == 0)
            {
                _logger.LogWarning(
                    "Valor alocado {ValorAlocado} menor que cotação mínima {Cotacao} para {Ticker}",
                    ativo.ValorAlocado,
                    cotacao.PrecoFechamento,
                    ativo.Ticker);
            }

            var saldoMaster = await _residuoCalculator.ObterSaldoMasterAsync(ativo.Ticker, cancellationToken);
            _logger.LogInformation("Saldo master {Ticker}: {Saldo} ações disponíveis", ativo.Ticker, saldoMaster);

            var saldoUtilizado = Math.Min(saldoMaster, quantidadeCalculada);
            var quantidadeFinal = quantidadeCalculada - saldoUtilizado;
            var residuoParaMaster = saldoMaster - saldoUtilizado;

            _logger.LogInformation("Saldo master {Ticker}: {Saldo} ações utilizadas", ativo.Ticker, saldoUtilizado);
            _logger.LogInformation("Quantidade final a comprar {Ticker}: {Quantidade}", ativo.Ticker, quantidadeFinal);
            _logger.LogInformation("Resíduo para master {Ticker}: {Residuo} ações", ativo.Ticker, residuoParaMaster);

            resultados.Add(new QuantidadeAtivoDto
            {
                Ticker = ativo.Ticker,
                Cotacao = cotacao.PrecoFechamento,
                ValorAlocado = ativo.ValorAlocado,
                QuantidadeCalculada = quantidadeCalculada,
                SaldoMasterDisponivel = saldoMaster,
                QuantidadeFinalComprar = quantidadeFinal,
                ResiduoParaMaster = residuoParaMaster
            });
        }

        return resultados.AsReadOnly();
    }

    private static int CalcularQuantidadeTruncada(decimal valorAlocado, decimal cotacao)
    {
        if (cotacao <= 0)
            return 0;

        var quantidade = valorAlocado / cotacao;
        return (int)Math.Truncate(quantidade);
    }
}
