using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Clientes.Domain.Events;

public class ClienteAdesaoRealizadaEvent : DomainEvent
{
    public long ClienteId { get; }
    public string Cpf { get; }
    public string Nome { get; }

    public ClienteAdesaoRealizadaEvent(long clienteId, string cpf, string nome)
    {
        ClienteId = clienteId;
        Cpf = cpf;
        Nome = nome;
    }
}
