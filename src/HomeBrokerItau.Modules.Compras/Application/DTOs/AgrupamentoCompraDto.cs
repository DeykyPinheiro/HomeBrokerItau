namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record AgrupamentoCompraDto
{
    public DateTime DataReferencia { get; init; }
    public IReadOnlyCollection<ClienteAporteDto> Clientes { get; init; } = Array.Empty<ClienteAporteDto>();
    public decimal ValorTotalConsolidado { get; init; }
    public int TotalClientes { get; init; }
}

public record ClienteAporteDto
{
    public long ClienteId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public decimal ValorAporte { get; init; }
    public decimal Proporcao { get; init; }
}
