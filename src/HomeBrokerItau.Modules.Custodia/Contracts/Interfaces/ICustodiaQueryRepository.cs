namespace HomeBrokerItau.Modules.Custodia.Contracts.Interfaces;

/// <summary>
/// Interface de consulta para custódia (read-only).
/// Usada por outros módulos para obter informações de custódia sem depender do Domain.
/// </summary>
public interface ICustodiaQueryRepository
{
    Task<CustodiaFilhoteDto?> GetByClienteIdAsync(long clienteId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustodiaFilhoteDto>> ListarAtivasAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetValorTotalCustodiaAsync(long clienteId, CancellationToken cancellationToken = default);
}

/// <summary>
/// DTO de custódia filhote para consultas.
/// </summary>
public class CustodiaFilhoteDto
{
    public long Id { get; set; }
    public long ClienteId { get; set; }
    public long ContaGraficaId { get; set; }
    public string NumeroContaGrafica { get; set; } = string.Empty;
    public decimal ValorTotal { get; set; }
    public List<PosicaoAtivoDto> Posicoes { get; set; } = new();
}

public class PosicaoAtivoDto
{
    public string CodigoAtivo { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoMedio { get; set; }
    public decimal ValorTotal { get; set; }
}
