using Serilog;
using Serilog.Enrichers;
using Serilog.Formatting.Json;

namespace HomeBrokerItau.Extensions;

/// <summary>
/// Extensões para configuração do Serilog.
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Configura o Serilog com enrichers e múltiplos sinks.
    /// </summary>
    public static IHostBuilder AddCustomSerilog(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithCorrelationId()
                .Enrich.WithEnvironmentName()
                .Enrich.WithThreadId()
                .Enrich.WithProperty("ApplicationName", "HomeBrokerItau")
                .Filter.ByExcluding(logEvent =>
                    logEvent.Properties.ContainsKey("RequestPath") &&
                    logEvent.Properties["RequestPath"].ToString().Contains("/health"))
                .WriteTo.Console(new JsonFormatter())
                .WriteTo.File(
                    path: "logs/app-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    formatter: new JsonFormatter());
        });
    }
}
