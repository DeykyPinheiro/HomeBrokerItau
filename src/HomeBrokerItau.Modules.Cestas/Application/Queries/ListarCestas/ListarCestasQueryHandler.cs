using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas;

public class ListarCestasQueryHandler : IRequestHandler<ListarCestasQuery, PaginatedList<CestaDto>>
{
    private readonly ICestaRepository _cestaRepository;

    public ListarCestasQueryHandler(ICestaRepository cestaRepository)
    {
        _cestaRepository = cestaRepository;
    }

    public async Task<PaginatedList<CestaDto>> Handle(ListarCestasQuery request, CancellationToken cancellationToken)
    {
        StatusCesta? status = null;
        if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<StatusCesta>(request.Status, true, out var parsedStatus))
        {
            status = parsedStatus;
        }

        var (items, totalCount) = await _cestaRepository.ListarPaginadoAsync(
            request.PageNumber,
            request.PageSize,
            status,
            request.Nome,
            request.DataCriacaoInicio,
            request.DataCriacaoFim,
            cancellationToken);

        var dtos = items.Select(c => new CestaDto(
            c.Id,
            c.Nome,
            c.Descricao,
            c.Status.ToString(),
            c.DataCriacao,
            c.DataDesativacao,
            c.Ativos.Count
        )).ToList();

        return new PaginatedList<CestaDto>
        {
            Items = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}