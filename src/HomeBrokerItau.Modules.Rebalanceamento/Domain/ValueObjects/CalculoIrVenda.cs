namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

public record CalculoIrVenda
{
    public long ClienteId { get; init; }
    public decimal TotalVendasMes { get; init; }
    public decimal LucroTotal { get; init; }
    public decimal ValorIr { get; init; }
    public bool Isento => TotalVendasMes <= 20000m;
}
