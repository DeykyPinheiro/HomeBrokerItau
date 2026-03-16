namespace HomeBrokerItau.Modules.Rebalanceamento.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando um rebalanceamento é solicitado.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class RebalanceamentoSolicitadoEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long RebalanceamentoId { get; set; }
    public long ClienteId { get; set; }
    public string TipoRebalanceamento { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public DateTime DataSolicitacao { get; set; }
}
