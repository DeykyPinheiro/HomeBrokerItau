using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Events;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// Base DbContext for module-specific database contexts.
/// Provides common functionality for domain event dispatching and outbox pattern.
/// </summary>
public abstract class ModuleDbContext : DbContext
{
    private readonly DomainEventDispatcher? _domainEventDispatcher;

    protected ModuleDbContext(DbContextOptions options) : base(options)
    {
    }

    protected ModuleDbContext(
        DbContextOptions options,
        DomainEventDispatcher domainEventDispatcher) : base(options)
    {
        _domainEventDispatcher = domainEventDispatcher;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Collect domain events before saving
        var domainEvents = ChangeTracker
            .Entries<Entity>()
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        // Clear domain events from entities
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            entry.Entity.ClearDomainEvents();
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        // Dispatch domain events after successful save
        if (_domainEventDispatcher != null && domainEvents.Any())
        {
            await _domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);
        }

        return result;
    }
}
