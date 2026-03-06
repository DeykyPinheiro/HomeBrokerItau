namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public record DesvioProporcaoDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal PercentualAlvo { get; init; }
    public decimal PercentualReal { get; init; }
    public decimal DiferencaPercentual { get; init; }
    public decimal ValorAlvo { get; init; }
    public decimal ValorReal { get; init; }
    public bool NecessitaRebalanceamento { get; init; }
    public string Status { get; init; } = string.Empty;
}
