using BuildingBlocks.Application;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;

public record AlterarValorAporteCommand(
    long ClienteId,
    decimal NovoValorAporte
) : IRequest<Result<Unit>>;
