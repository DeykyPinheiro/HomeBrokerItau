namespace HomeBrokerItau.Modules.Clientes.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando um cliente é cancelado.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class ClienteCanceladoEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long ClienteId { get; set; }
    public DateTime DataCancelamento { get; set; }
}
