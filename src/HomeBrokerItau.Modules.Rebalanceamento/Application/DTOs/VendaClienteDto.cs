namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public record VendaClienteDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Quantidade { get; init; }
    public decimal PrecoVenda { get; init; }
    public decimal ValorTotal { get; init; }
    public decimal Lucro { get; init; }
}
