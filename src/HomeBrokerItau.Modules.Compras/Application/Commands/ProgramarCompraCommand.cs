using MediatR;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ProgramarCompraCommand : IRequest<Result<Guid>>
{
    public Guid ClienteId { get; set; }
    public Guid CestaId { get; set; }
    public decimal ValorAporte { get; set; }
}