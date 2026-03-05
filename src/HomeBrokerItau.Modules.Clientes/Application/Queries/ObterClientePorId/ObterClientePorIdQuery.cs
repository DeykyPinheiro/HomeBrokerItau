using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Queries.ObterClientePorId;

public record ObterClientePorIdQuery(long Id) : IRequest<ClienteDetalheDto?>;
