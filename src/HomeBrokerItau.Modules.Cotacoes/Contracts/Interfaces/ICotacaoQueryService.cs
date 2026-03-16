namespace HomeBrokerItau.Modules.Cotacoes.Contracts.Interfaces;

/// <summary>
/// Interface de consulta para cotações (read-only).
/// Usada por outros módulos para obter informações de cotações sem depender do Domain.
/// </summary>
public interface ICotacaoQueryService
{
    Task<CotacaoDto?> GetCotacaoAsync(string codigoAtivo, DateTime data, CancellationToken cancellationToken = default);
    Task<decimal?> GetPrecoFechamentoAsync(string codigoAtivo, DateTime data, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CotacaoDto>> GetCotacoesPorDataAsync(DateTime data, CancellationToken cancellationToken = default);
}

/// <summary>
/// DTO de cotação para consultas.
/// </summary>
public class CotacaoDto
{
    public string CodigoAtivo { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public decimal PrecoAbertura { get; set; }
    public decimal PrecoMaximo { get; set; }
    public decimal PrecoMinimo { get; set; }
    public decimal PrecoFechamento { get; set; }
    public long VolumeNegociado { get; set; }
}
