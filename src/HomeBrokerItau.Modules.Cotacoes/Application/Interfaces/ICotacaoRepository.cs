using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;

namespace HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;

public interface ICotacaoRepository
{
    Task SalvarAsync(Cotacao cotacao, CancellationToken ct = default);
    Task SalvarLoteAsync(IEnumerable<Cotacao> cotacoes, CancellationToken ct = default);
    Task<Cotacao?> ObterPorTickerEDataAsync(string ticker, DateTime data, CancellationToken ct = default);
    Task<IEnumerable<Cotacao>> ObterPorDataAsync(DateTime data, CancellationToken ct = default);
    Task<IEnumerable<Cotacao>> ObterUltimasCotacoesAsync(CancellationToken ct = default);
    Task<Cotacao?> ObterUltimaCotacaoPorTickerAsync(string ticker, CancellationToken ct = default);
}