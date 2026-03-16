namespace HomeBrokerItau.Modules.Compras.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando uma compra programada é realizada.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class CompraRealizadaEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long CompraProgramadaId { get; set; }
    public DateTime DataReferencia { get; set; }
    public decimal ValorTotal { get; set; }
    public int TotalClientes { get; set; }
    public List<OrdemCompraDto> Ordens { get; set; } = new();
}

public class OrdemCompraDto
{
    public long Id { get; set; }
    public string CodigoAtivo { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }
    public decimal ValorTotal { get; set; }
}
