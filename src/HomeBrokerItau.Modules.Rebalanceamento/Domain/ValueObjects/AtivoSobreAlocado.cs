namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

public record AtivoSobreAlocado
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Quantidade { get; init; }
    public decimal PrecoAtual { get; init; }
    public decimal ValorVenda => Quantidade * PrecoAtual;
    public decimal PercentualExcedente { get; init; }
    public decimal PrecoMedio { get; init; }
    public decimal Lucro => Quantidade * (PrecoAtual - PrecoMedio);
}
