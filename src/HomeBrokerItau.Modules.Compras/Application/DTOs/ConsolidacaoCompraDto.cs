namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record ConsolidacaoCompraDto
{
    public long CestaId { get; init; }
    public IReadOnlyCollection<AtivoConsolidadoDto> Ativos { get; init; } = Array.Empty<AtivoConsolidadoDto>();
}

public record AtivoConsolidadoDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Percentual { get; init; }
    public decimal ValorAlocado { get; init; }
}
