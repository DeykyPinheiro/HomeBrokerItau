namespace HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

public record QuantidadeCalculada
{
    public string Ticker { get; init; } = string.Empty;
    public int QuantidadeBruta { get; init; }
    public int SaldoMasterUtilizado { get; init; }
    public int QuantidadeFinal { get; init; }
    public decimal ValorTotalOperacao { get; init; }
    public decimal PrecoMedioUnitario { get; init; }
}
