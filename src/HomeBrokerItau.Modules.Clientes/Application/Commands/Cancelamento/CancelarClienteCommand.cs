using MediatR;
using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.Cancelamento;

public record CancelarClienteCommand(long ClienteId) : IRequest<Result<Unit>>;

public class Unit
{
    public static readonly Unit Value = new();
    private Unit() { }
}