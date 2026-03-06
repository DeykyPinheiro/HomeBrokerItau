namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public record RebalanceamentoResultadoDto
{
    public long RebalanceamentoId { get; init; }
    public int TotalClientesProcessados { get; init; }
    public int TotalVendasRealizadas { get; init; }
    public int TotalComprasRealizadas { get; init; }
    public decimal ValorTotalVendas { get; init; }
    public decimal ValorTotalCompras { get; init; }
    public decimal ValorTotalIr { get; init; }
    public IReadOnlyCollection<RebalanceamentoClienteDto> Clientes { get; init; } = Array.Empty<RebalanceamentoClienteDto>();
}
