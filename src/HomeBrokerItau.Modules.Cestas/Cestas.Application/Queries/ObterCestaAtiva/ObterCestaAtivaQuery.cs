using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Queries.ObterCestaAtiva;

public record ObterCestaAtivaQuery : IRequest<CestaDetalheDto?>;
