using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Outbox;

/// <summary>
/// Interface for the outbox pattern implementation.
/// Stores domain events for guaranteed delivery to external systems.
/// </summary>
public interface IOutbox
{
    Task StoreAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OutboxMessage>> GetUnprocessedMessagesAsync(int batchSize = 100, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default);
    Task MarkAsFailedAsync(Guid messageId, string error, CancellationToken cancellationToken = default);
}
