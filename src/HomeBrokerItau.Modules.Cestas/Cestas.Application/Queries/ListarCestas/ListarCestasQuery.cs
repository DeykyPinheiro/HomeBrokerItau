using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas;

public record ListarCestasQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Status = null,
    string? Nome = null,
    DateTime? DataCriacaoInicio = null,
    DateTime? DataCriacaoFim = null
) : IRequest<PaginatedList<CestaDto>>;

public class PaginatedList<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
