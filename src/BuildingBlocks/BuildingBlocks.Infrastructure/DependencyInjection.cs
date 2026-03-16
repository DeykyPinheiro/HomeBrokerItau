using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Infrastructure.EventBus;
using BuildingBlocks.Infrastructure.Events;
using BuildingBlocks.Infrastructure.Outbox;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure;

/// <summary>
/// Extension methods for registering Building Blocks infrastructure services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Building Blocks infrastructure services to the DI container.
    /// </summary>
    public static IServiceCollection AddBuildingBlocksInfrastructure(
        this IServiceCollection services,
        Action<DbContextOptionsBuilder>? dbContextOptions = null)
    {
        // Add MediatR pipeline behaviors
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        // Add Event Bus
        services.AddSingleton<IEventBus, InMemoryEventBus>();

        // Add Outbox
        services.AddScoped<IOutbox, Outbox.Outbox>();

        // Add Domain Event Dispatcher
        services.AddScoped<DomainEventDispatcher>();

        // Add Outbox Processor as hosted service
        services.AddHostedService<OutboxProcessor>();

        // Add DbContext if options are provided
        if (dbContextOptions != null)
        {
            services.AddDbContext<DbContext>(dbContextOptions);
        }

        return services;
    }
}
