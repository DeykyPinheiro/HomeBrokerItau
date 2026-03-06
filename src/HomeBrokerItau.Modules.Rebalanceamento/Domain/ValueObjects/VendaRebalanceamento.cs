namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

public record VendaRebalanceamento
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Quantidade { get; init; }
    public decimal PrecoVenda { get; init; }
    public decimal PrecoMedio { get; init; }
    public decimal ValorVenda => Quantidade * PrecoVenda;
    public decimal Lucro => Quantidade * (PrecoVenda - PrecoMedio);
}
