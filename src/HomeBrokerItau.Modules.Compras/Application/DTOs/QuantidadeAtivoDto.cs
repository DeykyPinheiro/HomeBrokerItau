namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record QuantidadeAtivoDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Cotacao { get; init; }
    public decimal ValorAlocado { get; init; }
    public int QuantidadeCalculada { get; init; }
    public int SaldoMasterDisponivel { get; init; }
    public int QuantidadeFinalComprar { get; init; }
    public int ResiduoParaMaster { get; init; }
}

public record CalculoQuantidadeDto
{
    public DateTime DataReferencia { get; init; }
    public IReadOnlyCollection<QuantidadeAtivoDto> Ativos { get; init; } = Array.Empty<QuantidadeAtivoDto>();
    public decimal ValorTotalAlocado { get; init; }
}
