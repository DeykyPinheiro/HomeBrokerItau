namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public record RebalanceamentoDesvioResultadoDto
{
    public int TotalClientesAnalisados { get; init; }
    public int TotalClientesRebalanceados { get; init; }
    public int TotalClientesSemDesvio { get; init; }
    public decimal ValorTotalVendas { get; init; }
    public decimal ValorTotalCompras { get; init; }
    public decimal ValorTotalIr { get; init; }
    public IReadOnlyCollection<ClienteComDesvioDto> Clientes { get; init; } = Array.Empty<ClienteComDesvioDto>();
}
