using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace HomeBrokerItau.Extensions;

/// <summary>
/// Extensões para configuração de observabilidade com OpenTelemetry.
/// </summary>
public static class ObservabilityExtensions
{
    /// <summary>
    /// Configura o OpenTelemetry com tracing para ASP.NET Core.
    /// </summary>
    public static IServiceCollection AddCustomOpenTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        var serviceName = configuration["OpenTelemetry:ServiceName"] ?? "HomeBrokerItau";
        var serviceVersion = "1.0.0";
        var otlpEndpoint = configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317";

        services.AddOpenTelemetry()
            .WithTracing(tracing =>
            {
                tracing
                    .AddSource(serviceName)
                    .SetResourceBuilder(
                        ResourceBuilder.CreateDefault()
                            .AddService(serviceName: serviceName, serviceVersion: serviceVersion))
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.Filter = httpContext =>
                            !httpContext.Request.Path.StartsWithSegments("/health");
                    })
                    .AddHttpClientInstrumentation()
                    .AddConsoleExporter()
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(otlpEndpoint);
                    });

                // Sampling: AlwaysOn em Development
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    tracing.SetSampler(new AlwaysOnSampler());
                }
            });

        return services;
    }
}
