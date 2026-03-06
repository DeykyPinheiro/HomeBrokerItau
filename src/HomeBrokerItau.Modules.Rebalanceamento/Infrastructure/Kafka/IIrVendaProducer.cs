using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;

namespace HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Kafka;

public interface IIrVendaProducer
{
    Task ProduceAsync(IrVendaDto dto, CancellationToken cancellationToken);
}
