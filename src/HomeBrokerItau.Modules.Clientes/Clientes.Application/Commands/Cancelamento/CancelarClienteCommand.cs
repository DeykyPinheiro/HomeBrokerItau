using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.Cancelamento;

public record CancelarClienteCommand(long ClienteId) : IRequest<Result<Unit>>;
