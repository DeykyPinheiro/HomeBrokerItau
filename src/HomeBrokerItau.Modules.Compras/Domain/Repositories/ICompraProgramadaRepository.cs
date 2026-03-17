using HomeBrokerItau.Modules.Compras.Domain.Entities;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Domain.Repositories;

public interface ICompraProgramadaRepository
{
    Task AdicionarAsync(CompraProgramada compra, CancellationToken cancellationToken = default);
    Task<bool> ExisteExecucaoParaDataAsync(DateTime data, CancellationToken cancellationToken = default);
    Task RegistrarExecucaoAsync(DateTime data, string correlationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CompraProgramada>> ObterPendentesPorDataAsync(DateTime data, CancellationToken cancellationToken = default);
}
