using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Services;

public class CotacaoProvider : ICotacaoProvider
{
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly ILogger<CotacaoProvider> _logger;

    public CotacaoProvider(
        ICotacaoRepository cotacaoRepository,
        ILogger<CotacaoProvider> logger)
    {
        _cotacaoRepository = cotacaoRepository;
        _logger = logger;
    }

    public async Task<CotacaoDto?> ObterCotacaoAsync(string ticker, CancellationToken cancellationToken)
    {
        var cotacao = await _cotacaoRepository.ObterUltimaCotacaoPorTickerAsync(ticker, cancellationToken);

        if (cotacao == null)
        {
            _logger.LogWarning("Cotação não encontrada para ticker {Ticker}", ticker);
            return null;
        }

        _logger.LogInformation(
            "Cotação {Ticker}: R$ {Cotacao} (pregão {Data})",
            ticker,
            cotacao.PrecoFechamento,
            cotacao.DataPregao.ToString("yyyy-MM-dd"));

        return new CotacaoDto
        {
            Ticker = cotacao.Ticker,
            PrecoFechamento = cotacao.PrecoFechamento,
            DataPregao = cotacao.DataPregao
        };
    }

    public async Task<IReadOnlyCollection<CotacaoDto>> ObterCotacoesAsync(IEnumerable<string> tickers, CancellationToken cancellationToken)
    {
        var listaTickers = tickers.ToList();
        var cotacoes = new List<CotacaoDto>();

        foreach (var ticker in listaTickers)
        {
            var cotacao = await ObterCotacaoAsync(ticker, cancellationToken);
            if (cotacao != null)
            {
                cotacoes.Add(cotacao);
            }
        }

        return cotacoes.AsReadOnly();
    }
}
