namespace HomeBrokerItau.Modules.Compras.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando uma distribuição de compra é realizada.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class DistribuicaoRealizadaEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long DistribuicaoId { get; set; }
    public long ClienteId { get; set; }
    public string CodigoAtivo { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoMedio { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime DataDistribuicao { get; set; }
}
