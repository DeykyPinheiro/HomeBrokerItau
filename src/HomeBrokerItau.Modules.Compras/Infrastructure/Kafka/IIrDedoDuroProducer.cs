using HomeBrokerItau.Modules.Compras.Application.DTOs;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Kafka;

public interface IIrDedoDuroProducer
{
    Task ProduceAsync(IrDedoDuroDto dto, CancellationToken cancellationToken);
}
