using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;

namespace HomeBrokerItau.Modules.Cestas.Application.Interfaces;

public interface ICestaRepository
{
    Task<Cesta?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default);
    Task<Cesta?> ObterCestaAtivaAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Cesta>> ListarTodasAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Cesta>> ListarPorStatusAsync(StatusCesta status, CancellationToken cancellationToken = default);
    Task<bool> ExisteCestaAtivaAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(Cesta cesta, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Cesta cesta, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Cesta> Items, int TotalCount)> ListarPaginadoAsync(
        int pageNumber,
        int pageSize,
        StatusCesta? status = null,
        string? nome = null,
        DateTime? dataCriacaoInicio = null,
        DateTime? dataCriacaoFim = null,
        CancellationToken cancellationToken = default);
}
