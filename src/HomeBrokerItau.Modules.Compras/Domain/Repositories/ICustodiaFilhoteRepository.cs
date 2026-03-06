using HomeBrokerItau.Modules.Custodia.Domain.Entities;

namespace HomeBrokerItau.Modules.Compras.Domain.Repositories;

public interface ICustodiaFilhoteRepository
{
    Task<CustodiaFilhote?> ObterPorClienteETickerAsync(long clienteId, string ticker, CancellationToken cancellationToken);
    Task AtualizarAsync(CustodiaFilhote custodia, CancellationToken cancellationToken);
    Task AdicionarAsync(CustodiaFilhote custodia, CancellationToken cancellationToken);
}
