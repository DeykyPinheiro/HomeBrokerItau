using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.EventBus;

/// <summary>
/// In-memory implementation of the event bus for development/testing.
/// In production, this should be replaced with a message broker like Kafka or RabbitMQ.
/// </summary>
public class InMemoryEventBus : IEventBus
{
    private readonly ILogger<InMemoryEventBus> _logger;

    public InMemoryEventBus(ILogger<InMemoryEventBus> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : DomainEvent
    {
        var eventName = typeof(TEvent).Name;
        var eventJson = JsonSerializer.Serialize(@event, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        _logger.LogInformation(
            "[EventBus] Publishing event: {EventName} | Payload: {EventPayload}",
            eventName, eventJson);

        // In a real implementation, this would publish to a message broker
        return Task.CompletedTask;
    }
}
