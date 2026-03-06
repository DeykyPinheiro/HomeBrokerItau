namespace HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

public record DistribuicaoCalculada
{
    public long ClienteId { get; init; }
    public string Ticker { get; init; } = string.Empty;
    public int QuantidadeDistribuida { get; init; }
    public decimal ProporcaoAplicada { get; init; }
    public int QuantidadeTotalDisponivel { get; init; }
    public int Residuo { get; init; }
}
