using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.EventBus;
using HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Outbox;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Events;

/// <summary>
/// Dispatches domain events to both internal handlers (MediatR) and external systems (EventBus/Outbox).
/// </summary>
public class DomainEventDispatcher
{
    private readonly IMediator _mediator;
    private readonly IEventBus _eventBus;
    private readonly IOutbox _outbox;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(
        IMediator mediator,
        IEventBus eventBus,
        IOutbox outbox,
        ILogger<DomainEventDispatcher> logger)
    {
        _mediator = mediator;
        _eventBus = eventBus;
        _outbox = outbox;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<DomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            try
            {
                // Dispatch to internal handlers via MediatR
                await _mediator.Publish(domainEvent, cancellationToken);

                // Store in outbox for guaranteed external delivery
                await _outbox.StoreAsync(domainEvent, cancellationToken);

                _logger.LogDebug(
                    "Dispatched domain event: {EventType}",
                    domainEvent.GetType().Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to dispatch domain event: {EventType}",
                    domainEvent.GetType().Name);
                throw;
            }
        }
    }
}
