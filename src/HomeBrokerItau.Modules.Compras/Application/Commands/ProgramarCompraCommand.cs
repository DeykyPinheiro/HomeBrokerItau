using MediatR;
using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ProgramarCompraCommand : IRequest<Result<Guid>>
{
    public Guid ClienteId { get; set; }
    public Guid CestaId { get; set; }
    public decimal ValorAporte { get; set; }
}