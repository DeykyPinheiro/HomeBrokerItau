using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Outbox;

/// <summary>
/// Implementation of the outbox pattern using EF Core.
/// </summary>
public class Outbox : IOutbox
{
    private readonly DbContext _dbContext;

    public Outbox(DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task StoreAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var message = new OutboxMessage
        {
            EventType = domainEvent.GetType().FullName!,
            Payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }),
            OccurredOn = domainEvent.OccurredOn
        };

        _dbContext.Set<OutboxMessage>().Add(message);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetUnprocessedMessagesAsync(int batchSize = 100, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<OutboxMessage>()
            .Where(m => m.ProcessedOn == null && m.RetryCount < 3)
            .OrderBy(m => m.OccurredOn)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.Set<OutboxMessage>()
            .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

        if (message != null)
        {
            message.ProcessedOn = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task MarkAsFailedAsync(Guid messageId, string error, CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.Set<OutboxMessage>()
            .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

        if (message != null)
        {
            message.Error = error;
            message.RetryCount++;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
