namespace HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

public record SeparacaoLote
{
    public int QuantidadeLotePadrao { get; init; }
    public int QuantidadeFracionario { get; init; }
    public string TickerLotePadrao { get; init; } = string.Empty;
    public string TickerFracionario { get; init; } = string.Empty;

    public int QuantidadeTotal => QuantidadeLotePadrao + QuantidadeFracionario;
}
