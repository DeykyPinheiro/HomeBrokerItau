namespace HomeBrokerItau.Modules.BuildingBlocks.Domain;

/// <summary>
/// Base class for all domain events.
/// Domain events represent significant occurrences within the domain that other parts of the system may need to react to.
/// </summary>
public abstract class DomainEvent
{
    public Guid Id { get; }
    public DateTime OccurredOn { get; }

    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
    }
}
