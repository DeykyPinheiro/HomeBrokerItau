using HomeBrokerItau.Modules.Compras.Domain.Entities;
using HomeBrokerItau.Shared.Abstractions;

namespace HomeBrokerItau.Modules.Compras.Domain.Repositories;

public interface ICompraProgramadaRepository : IRepository<CompraProgramada>
{
    Task<bool> ExisteExecucaoParaDataAsync(DateTime data, CancellationToken cancellationToken = default);
    Task RegistrarExecucaoAsync(DateTime data, string correlationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CompraProgramada>> ObterPendentesPorDataAsync(DateTime data, CancellationToken cancellationToken = default);
}
