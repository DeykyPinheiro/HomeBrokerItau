namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

public record DesvioProporcao
{
    public string Ticker { get; init; } = string.Empty;
    public decimal PercentualAlvo { get; init; }
    public decimal PercentualReal { get; init; }
    public decimal ValorAlvo { get; init; }
    public decimal ValorReal { get; init; }
    public decimal DiferencaPercentual => PercentualReal - PercentualAlvo;
    public decimal DiferencaValor => ValorReal - ValorAlvo;
    public bool EstaSobreAlocado => DiferencaPercentual > 0;
    public bool EstaSubAlocado => DiferencaPercentual < 0;

    public bool NecessitaRebalanceamento(decimal limiar) => Math.Abs(DiferencaPercentual) >= limiar;
}
