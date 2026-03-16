namespace HomeBrokerItau.Modules.Clientes.Contracts.Interfaces;

/// <summary>
/// Interface de consulta para clientes (read-only).
/// Usada por outros módulos para obter informações de clientes sem depender do Domain.
/// </summary>
public interface IClienteQueryRepository
{
    Task<ClienteDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ClienteDto?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task<bool> ExisteCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ClienteResumoDto>> ListarAtivosAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// DTO de cliente para consultas.
/// </summary>
public class ClienteDto
{
    public long Id { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal ValorAporteMensal { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime DataAdesao { get; set; }
    public DateTime? DataCancelamento { get; set; }
}

/// <summary>
/// DTO resumido de cliente para listagens.
/// </summary>
public class ClienteResumoDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public decimal ValorAporteMensal { get; set; }
}
