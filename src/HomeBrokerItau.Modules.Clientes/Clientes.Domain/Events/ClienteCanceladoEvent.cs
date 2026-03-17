using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Clientes.Domain.Events;

public class ClienteCanceladoEvent : DomainEvent
{
    public long ClienteId { get; }

    public ClienteCanceladoEvent(long clienteId)
    {
        ClienteId = clienteId;
    }
}
