namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public record ClienteComDesvioDto
{
    public long ClienteId { get; init; }
    public string NomeCliente { get; init; } = string.Empty;
    public bool FoiRebalanceado { get; init; }
    public string Motivo { get; init; } = string.Empty;
    public IReadOnlyCollection<DesvioProporcaoDto> Desvios { get; init; } = Array.Empty<DesvioProporcaoDto>();
    public decimal ValorIr { get; init; }
}
