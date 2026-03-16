namespace HomeBrokerItau.Modules.IR.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando um IR Dedo-Duro é gerado.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class IrDedoDuroGeradoEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long IrDedoDuroId { get; set; }
    public long ClienteId { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public int AnoCalendario { get; set; }
    public decimal ValorTotalVendas { get; set; }
    public decimal ImpostoDevido { get; set; }
    public DateTime DataGeracao { get; set; }
}
