namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record ExecucaoManualResponseDto
{
    public Guid ExecucaoId { get; init; }
    public DateTime DataReferencia { get; init; }
    public DateTime DataExecucao { get; init; }
    public string TipoExecucao { get; init; } = "MANUAL";
    public int TotalClientes { get; init; }
    public decimal ValorTotalConsolidado { get; init; }
    public int QuantidadeAtivosComprados { get; init; }
    public IReadOnlyCollection<string> TickersComprados { get; init; } = Array.Empty<string>();
    public string Status { get; init; } = "SUCESSO";
    public string? Mensagem { get; init; }
}
