using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Clientes.Domain.Events;

public class ValorAporteAlteradoEvent : DomainEvent
{
    public long ClienteId { get; }
    public decimal ValorAnterior { get; }
    public decimal ValorNovo { get; }

    public ValorAporteAlteradoEvent(long clienteId, decimal valorAnterior, decimal valorNovo)
    {
        ClienteId = clienteId;
        ValorAnterior = valorAnterior;
        ValorNovo = valorNovo;
    }
}
