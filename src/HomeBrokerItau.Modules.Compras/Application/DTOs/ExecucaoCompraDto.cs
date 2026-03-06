using HomeBrokerItau.Modules.Compras.Domain.Enums;

namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record ExecucaoCompraDto
{
    public Guid ExecucaoId { get; init; }
    public DateTime DataReferencia { get; init; }
    public IReadOnlyCollection<OrdemCompraDto> Ordens { get; init; } = Array.Empty<OrdemCompraDto>();
    public decimal ValorTotalExecutado { get; init; }
}

public record OrdemCompraDto
{
    public string Ticker { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal PrecoUnitario { get; init; }
    public decimal ValorTotal { get; init; }
    public TipoOrdem TipoOrdem { get; init; }
}
