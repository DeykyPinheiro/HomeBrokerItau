using HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;
using BuildingBlocks.Application;
using MediatR;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Queries.ConsultarDesviosProporcao;

public class ConsultarDesviosProporcaoQuery : IRequest<Result<IReadOnlyCollection<DesvioProporcaoDto>>>
{
    public long ClienteId { get; init; }
    public decimal LimiarDesvioPercentual { get; init; } = 5.0m;
}