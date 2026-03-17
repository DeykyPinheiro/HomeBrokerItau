using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas;

public class ObterHistoricoCestasQueryHandler : IRequestHandler<ObterHistoricoCestasQuery, List<CestaDto>>
{
    private readonly ICestaRepository _cestaRepository;

    public ObterHistoricoCestasQueryHandler(ICestaRepository cestaRepository)
    {
        _cestaRepository = cestaRepository;
    }

    public async Task<List<CestaDto>> Handle(ObterHistoricoCestasQuery request, CancellationToken cancellationToken)
    {
        var cestas = await _cestaRepository.ListarTodasAsync(cancellationToken);
        return cestas
            .OrderByDescending(c => c.DataCriacao)
            .Select(c => new CestaDto(
                c.Id,
                c.Nome,
                c.Descricao,
                c.Status.ToString(),
                c.DataCriacao,
                c.DataDesativacao,
                c.Ativos.Count
            ))
            .ToList();
    }
}
