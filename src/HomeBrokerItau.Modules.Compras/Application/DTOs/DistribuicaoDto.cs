namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record DistribuicaoClienteDto
{
    public long ClienteId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public IReadOnlyCollection<DistribuicaoAtivoDto> Ativos { get; init; } = Array.Empty<DistribuicaoAtivoDto>();
}

public record DistribuicaoAtivoDto
{
    public string Ticker { get; init; } = string.Empty;
    public int QuantidadeRecebida { get; init; }
    public decimal PrecoMedioAnterior { get; init; }
    public decimal PrecoMedioNovo { get; init; }
    public decimal PrecoUnitarioCompra { get; init; }
}

public record AtualizacaoPrecoMedioDto
{
    public long ClienteId { get; init; }
    public string Ticker { get; init; } = string.Empty;
    public int QuantidadeAnterior { get; init; }
    public int QuantidadeNova { get; init; }
    public decimal PrecoMedioAnterior { get; init; }
    public decimal PrecoMedioNovo { get; init; }
}

public record DistribuicaoResultadoDto
{
    public int TotalAtivosDistribuidos { get; init; }
    public int TotalClientesAtendidos { get; init; }
    public IReadOnlyCollection<ResiduoAtivoDto> Residuos { get; init; } = Array.Empty<ResiduoAtivoDto>();
}

public record ResiduoAtivoDto
{
    public string Ticker { get; init; } = string.Empty;
    public int Quantidade { get; init; }
}
