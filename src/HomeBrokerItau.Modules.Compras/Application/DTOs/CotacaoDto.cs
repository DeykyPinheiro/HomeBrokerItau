namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record CotacaoDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal PrecoFechamento { get; init; }
    public DateTime DataPregao { get; init; }
}
