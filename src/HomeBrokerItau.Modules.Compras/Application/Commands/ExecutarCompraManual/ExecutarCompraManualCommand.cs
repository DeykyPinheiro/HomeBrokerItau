using MediatR;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Application.Commands.ExecutarCompraManual;

public record ExecutarCompraManualCommand : IRequest<Result<ExecucaoManualResponseDto>>
{
    public DateTime? DataReferencia { get; init; }
    public string IpOrigem { get; init; } = string.Empty;
}