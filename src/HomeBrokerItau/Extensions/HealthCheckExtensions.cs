using Confluent.Kafka;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace HomeBrokerItau.Extensions;

/// <summary>
/// Extensões para configuração de health checks.
/// </summary>
public static class HealthCheckExtensions
{
    /// <summary>
    /// Configura health checks para MySQL, Kafka e self.
    /// </summary>
    public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        var kafkaBootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092";

        services.AddHealthChecks()
            .AddMySql(
                connectionString: connectionString!,
                name: "mysql",
                tags: new[] { "infra", "database" })
            .AddKafka(
                config: new ProducerConfig { BootstrapServers = kafkaBootstrapServers },
                name: "kafka",
                tags: new[] { "infra", "messaging" })
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "self" });

        return services;
    }
}

/// <summary>
/// Writer customizado para respostas de health check.
/// </summary>
public static class HealthCheckResponseWriter
{
    /// <summary>
    /// Escreve a resposta do health check em formato JSON.
    /// </summary>
    public static Task WriteResponse(HttpContext context, HealthReport healthReport)
    {
        context.Response.ContentType = "application/json";

        var result = new
        {
            status = healthReport.Status.ToString(),
            totalDuration = healthReport.TotalDuration.TotalMilliseconds,
            checks = healthReport.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                duration = entry.Value.Duration.TotalMilliseconds,
                exception = entry.Value.Exception?.Message,
                data = entry.Value.Data
            })
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(result, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        }));
    }
}
