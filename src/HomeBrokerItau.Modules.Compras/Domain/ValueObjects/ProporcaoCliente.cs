namespace HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

public record ProporcaoCliente
{
    public long ClienteId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public decimal ValorAporte { get; init; }
    public decimal Proporcao { get; init; }
    public decimal Percentual => Proporcao * 100;
}
