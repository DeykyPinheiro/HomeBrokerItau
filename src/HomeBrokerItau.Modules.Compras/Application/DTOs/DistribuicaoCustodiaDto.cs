namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record DistribuicaoCustodiaDto
{
    public Guid ClienteId { get; init; }
    public string Ticker { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal PrecoMedioAtualizado { get; init; }
}

public record DistribuicaoResult
{
    public IReadOnlyCollection<DistribuicaoCustodiaDto> Distribuicoes { get; init; } = Array.Empty<DistribuicaoCustodiaDto>();
    public IReadOnlyCollection<ResiduoMaster> Residuos { get; init; } = Array.Empty<ResiduoMaster>();
}

public record ResiduoMaster
{
    public string Ticker { get; init; } = string.Empty;
    public int Quantidade { get; init; }
}
