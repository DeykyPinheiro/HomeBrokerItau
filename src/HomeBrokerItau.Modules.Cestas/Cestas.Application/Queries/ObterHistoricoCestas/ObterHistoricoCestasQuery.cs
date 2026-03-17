using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas;

public record ObterHistoricoCestasQuery : IRequest<List<CestaDto>>;
