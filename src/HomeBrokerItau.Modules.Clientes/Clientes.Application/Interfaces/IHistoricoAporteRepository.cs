using HomeBrokerItau.Modules.Clientes.Domain.Entities;

namespace HomeBrokerItau.Modules.Clientes.Application.Interfaces;

public interface IHistoricoAporteRepository
{
    Task<IReadOnlyCollection<HistoricoAporte>> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(HistoricoAporte historicoAporte, CancellationToken cancellationToken = default);
}
