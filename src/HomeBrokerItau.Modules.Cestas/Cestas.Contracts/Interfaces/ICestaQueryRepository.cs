namespace HomeBrokerItau.Modules.Cestas.Contracts.Interfaces;

/// <summary>
/// Interface de consulta para cestas (read-only).
/// Usada por outros módulos para obter informações de cestas sem depender do Domain.
/// </summary>
public interface ICestaQueryRepository
{
    Task<CestaDto?> GetAtivaAsync(CancellationToken cancellationToken = default);
    Task<CestaDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CestaDto>> ListarHistoricoAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// DTO de cesta para consultas.
/// </summary>
public class CestaDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Ativa { get; set; }
    public DateTime DataInicioVigencia { get; set; }
    public DateTime? DataFimVigencia { get; set; }
    public List<AtivoCestaInfoDto> Ativos { get; set; } = new();
}

public class AtivoCestaInfoDto
{
    public string CodigoAtivo { get; set; } = string.Empty;
    public decimal Percentual { get; set; }
}
