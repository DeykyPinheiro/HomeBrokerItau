using HomeBrokerItau.Modules.Compras.Application.DTOs;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public interface ICotacaoProvider
{
    Task<CotacaoDto?> ObterCotacaoAsync(string ticker, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<CotacaoDto>> ObterCotacoesAsync(IEnumerable<string> tickers, CancellationToken cancellationToken);
}
