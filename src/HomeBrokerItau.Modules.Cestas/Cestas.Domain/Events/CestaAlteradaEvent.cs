using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Cestas.Domain.Events;

public class CestaAlteradaEvent : DomainEvent
{
    public long CestaAnteriorId { get; }
    public long NovaCestaId { get; }
    public DateTime DataAlteracao { get; }

    public CestaAlteradaEvent(long cestaAnteriorId, long novaCestaId)
    {
        CestaAnteriorId = cestaAnteriorId;
        NovaCestaId = novaCestaId;
        DataAlteracao = DateTime.UtcNow;
    }
}
