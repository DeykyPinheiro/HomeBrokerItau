using MediatR;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.BuildingBlocks.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var correlationId = Guid.NewGuid();

        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Handling {RequestName}",
            correlationId, requestName);

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var response = await next();
            stopwatch.Stop();

            _logger.LogInformation(
                "[CorrelationId: {CorrelationId}] Handled {RequestName} in {ElapsedMs}ms",
                correlationId, requestName, stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(
                ex,
                "[CorrelationId: {CorrelationId}] Error handling {RequestName} after {ElapsedMs}ms",
                correlationId, requestName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
