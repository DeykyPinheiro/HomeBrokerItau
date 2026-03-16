using HomeBrokerItau.Modules.Clientes.Domain.Entities;

namespace HomeBrokerItau.Modules.Clientes.Application.Interfaces;

public interface ICustodiaFilhoteRepository
{
    Task<CustodiaFilhote?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default);
    Task<CustodiaFilhote?> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(CustodiaFilhote custodiaFilhote, CancellationToken cancellationToken = default);
}
