using MediatR;
using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;

public record AlterarValorAporteCommand(
    long ClienteId,
    decimal NovoValorAporte
) : IRequest<Result<Unit>>;

public class Unit
{
    public static readonly Unit Value = new();
    private Unit() { }
}