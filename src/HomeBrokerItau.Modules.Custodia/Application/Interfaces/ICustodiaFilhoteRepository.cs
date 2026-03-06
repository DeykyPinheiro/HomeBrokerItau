using HomeBrokerItau.Modules.Custodia.Domain.Entities;

namespace HomeBrokerItau.Modules.Custodia.Application.Interfaces;

public interface ICustodiaFilhoteRepository
{
    Task<IReadOnlyCollection<CustodiaFilhote>> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default);
    Task<CustodiaFilhote?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(CustodiaFilhote custodiaFilhote, CancellationToken cancellationToken = default);
    Task AtualizarAsync(CustodiaFilhote custodiaFilhote, CancellationToken cancellationToken = default);
}