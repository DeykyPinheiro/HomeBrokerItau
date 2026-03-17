namespace HomeBrokerItau.Modules.Clientes.Contracts.Events;

/// <summary>
/// Evento de integração disparado quando um cliente realiza adesão ao sistema.
/// Usado para comunicação entre módulos via Event Bus.
/// </summary>
public class ClienteAdesaoRealizadaEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public long ClienteId { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal ValorAporteMensal { get; set; }
    public DateTime DataAdesao { get; set; }
}
