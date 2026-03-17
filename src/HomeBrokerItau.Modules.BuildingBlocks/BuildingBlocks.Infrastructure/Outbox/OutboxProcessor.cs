using HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.EventBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting; // BackgroundService from Hosting.Abstractions
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Outbox;

/// <summary>
/// Background service that processes outbox messages and publishes them to the event bus.
/// </summary>
public class OutboxProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessor> _logger;
    private readonly TimeSpan _processingInterval = TimeSpan.FromSeconds(10);

    public OutboxProcessor(
        IServiceProvider serviceProvider,
        ILogger<OutboxProcessor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OutboxProcessor started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing outbox messages");
            }

            await Task.Delay(_processingInterval, stoppingToken);
        }

        _logger.LogInformation("OutboxProcessor stopped");
    }

    private async Task ProcessOutboxMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var outbox = scope.ServiceProvider.GetRequiredService<IOutbox>();
        var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

        var messages = await outbox.GetUnprocessedMessagesAsync(batchSize: 100, cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                // Deserialize and publish to event bus
                var eventType = Type.GetType(message.EventType);
                if (eventType != null)
                {
                    var @event = JsonSerializer.Deserialize(message.Payload, eventType);
                    if (@event != null)
                    {
                        var publishMethod = typeof(IEventBus).GetMethod(nameof(IEventBus.PublishAsync))!
                            .MakeGenericMethod(eventType);
                        await (Task)publishMethod.Invoke(eventBus, new[] { @event, cancellationToken })!;
                    }
                }

                await outbox.MarkAsProcessedAsync(message.Id, cancellationToken);
                _logger.LogDebug("Processed outbox message: {MessageId}", message.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process outbox message: {MessageId}", message.Id);
                await outbox.MarkAsFailedAsync(message.Id, ex.Message, cancellationToken);
            }
        }
    }
}
