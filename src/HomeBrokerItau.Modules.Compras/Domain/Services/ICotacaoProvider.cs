using HomeBrokerItau.Modules.Compras.Application.DTOs;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public interface ICotacaoProvider
{
    Task<CotacaoDto?> ObterCotacaoAsync(string ticker, CancellationToken cancellationToken);
    Task<CotacaoDto?> ObterCotacaoAsync(string ticker, DateTime dataReferencia, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<CotacaoDto>> ObterCotacoesAsync(IEnumerable<string> tickers, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<CotacaoDto>> ObterCotacoesAsync(IEnumerable<string> tickers, DateTime dataReferencia, CancellationToken cancellationToken);
}
