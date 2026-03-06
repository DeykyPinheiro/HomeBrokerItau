namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public record CompraClienteDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Quantidade { get; init; }
    public decimal PrecoCompra { get; init; }
    public decimal ValorTotal { get; init; }
}
