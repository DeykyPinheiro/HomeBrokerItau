namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

public record CompraRebalanceamento
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Quantidade { get; init; }
    public decimal PrecoCompra { get; init; }
    public decimal ValorCompra => Quantidade * PrecoCompra;
}
