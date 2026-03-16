namespace HomeBrokerItau.Modules.Clientes.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando o valor de aporte de um cliente é alterado.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class ValorAporteAlteradoEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long ClienteId { get; set; }
    public decimal ValorAnterior { get; set; }
    public decimal NovoValor { get; set; }
    public DateTime DataAlteracao { get; set; }
}
