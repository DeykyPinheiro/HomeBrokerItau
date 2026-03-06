using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public class SeparadorLoteService : ISeparadorLoteService
{
    private const int TamanhoLotePadrao = 100;
    private const string SufixoFracionario = "F";
    private readonly ILogger<SeparadorLoteService> _logger;

    public SeparadorLoteService(ILogger<SeparadorLoteService> logger)
    {
        _logger = logger;
    }

    public SeparacaoLote Separar(int quantidadeTotal, string ticker)
    {
        if (quantidadeTotal <= 0)
        {
            return new SeparacaoLote
            {
                QuantidadeLotePadrao = 0,
                QuantidadeFracionario = 0,
                TickerLotePadrao = ticker,
                TickerFracionario = $"{ticker}{SufixoFracionario}"
            };
        }

        // RN-031: Quantidades >= 100 em lote padrão (múltiplos de 100)
        var quantidadeLotePadrao = (quantidadeTotal / TamanhoLotePadrao) * TamanhoLotePadrao;

        // RN-032: Restante (1-99) em mercado fracionário
        var quantidadeFracionario = quantidadeTotal - quantidadeLotePadrao;

        // RN-033: No fracionário, ticker recebe sufixo "F"
        var tickerFracionario = $"{ticker}{SufixoFracionario}";

        _logger.LogInformation(
            "Ordens criadas: {Ticker} - Lote: {Lote}, Frac: {Frac}",
            ticker, quantidadeLotePadrao, quantidadeFracionario);

        return new SeparacaoLote
        {
            QuantidadeLotePadrao = quantidadeLotePadrao,
            QuantidadeFracionario = quantidadeFracionario,
            TickerLotePadrao = ticker,
            TickerFracionario = tickerFracionario
        };
    }
}
