using BuildingBlocks.Domain;

namespace BuildingBlocks.Infrastructure.EventBus;

/// <summary>
/// Interface for publishing domain events to external systems.
/// </summary>
public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : DomainEvent;
}
