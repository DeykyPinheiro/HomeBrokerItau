using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Queries.ListarClientes;

public record ListarClientesQuery(
    string? Status = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PaginatedList<ClienteDto>>;

public class PaginatedList<T>
{
    public IReadOnlyCollection<T> Items { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;

    public PaginatedList(IReadOnlyCollection<T> items, int page, int pageSize, int totalCount)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
    }
}
