namespace HomeBrokerItau.Modules.Cestas.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando uma cesta é alterada.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class CestaAlteradaEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long CestaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Ativa { get; set; }
    public DateTime DataInicioVigencia { get; set; }
    public DateTime? DataFimVigencia { get; set; }
    public List<AtivoCestaDto> Ativos { get; set; } = new();
}

public class AtivoCestaDto
{
    public string CodigoAtivo { get; set; } = string.Empty;
    public decimal Percentual { get; set; }
}
