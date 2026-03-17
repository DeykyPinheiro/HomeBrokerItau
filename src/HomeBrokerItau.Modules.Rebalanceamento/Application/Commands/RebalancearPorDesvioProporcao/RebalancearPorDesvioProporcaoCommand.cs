using HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using MediatR;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorDesvioProporcao;

public class RebalancearPorDesvioProporcaoCommand : IRequest<Result<RebalanceamentoDesvioResultadoDto>>
{
    public long? ClienteId { get; init; }
    public decimal LimiarDesvioPercentual { get; init; } = 5.0m;
    public DateTime DataReferencia { get; init; } = DateTime.Today;
}