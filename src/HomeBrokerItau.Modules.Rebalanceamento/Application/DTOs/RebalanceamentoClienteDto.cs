namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public record RebalanceamentoClienteDto
{
    public long ClienteId { get; init; }
    public string NomeCliente { get; init; } = string.Empty;
    public IReadOnlyCollection<VendaClienteDto> Vendas { get; init; } = Array.Empty<VendaClienteDto>();
    public IReadOnlyCollection<CompraClienteDto> Compras { get; init; } = Array.Empty<CompraClienteDto>();
    public decimal ValorIr { get; init; }
}
