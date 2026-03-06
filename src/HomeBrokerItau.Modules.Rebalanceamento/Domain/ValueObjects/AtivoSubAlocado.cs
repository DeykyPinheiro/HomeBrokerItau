namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

public record AtivoSubAlocado
{
    public string Ticker { get; init; } = string.Empty;
    public decimal ValorAComprar { get; init; }
    public decimal PercentualDeficit { get; init; }
    public decimal PrecoAtual { get; init; }
    public decimal QuantidadeAComprar => Math.Truncate(ValorAComprar / PrecoAtual);
    public decimal ValorEfetivoCompra => QuantidadeAComprar * PrecoAtual;
}
