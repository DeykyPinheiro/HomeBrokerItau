using HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

namespace HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Kafka;

public interface IIrVendaProducer
{
    Task ProduceAsync(IrVendaDto dto, CancellationToken cancellationToken);
}
