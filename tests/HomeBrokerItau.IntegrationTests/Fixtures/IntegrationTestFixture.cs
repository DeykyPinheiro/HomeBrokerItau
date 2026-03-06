using HomeBrokerItau.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.IntegrationTests.Fixtures;

public class IntegrationTestFixture : IAsyncLifetime
{
    public MySqlTestContainer MySqlContainer { get; private set; } = null!;
    public KafkaTestContainer KafkaContainer { get; private set; } = null!;
    public WebApplicationFactory<Program> Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        MySqlContainer = new MySqlTestContainer();
        KafkaContainer = new KafkaTestContainer();

        await MySqlContainer.InitializeAsync();
        await KafkaContainer.InitializeAsync();

        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    var connectionString = MySqlContainer.ConnectionString;
                    var kafkaBootstrap = KafkaContainer.BootstrapServers;

                    var testConfig = new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:Default"] = connectionString,
                        ["Kafka:BootstrapServers"] = kafkaBootstrap,
                        ["Kafka:TopicIrDedoDuro"] = "ir-dedo-duro-test"
                    };

                    config.AddInMemoryCollection(testConfig);
                });

                builder.ConfigureServices(services =>
                {
                    // Remover configuração existente do DbContext
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<HomeBrokerDbContext>));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    // Adicionar DbContext com connection string do container
                    services.AddDbContext<HomeBrokerDbContext>(options =>
                    {
                        options.UseMySql(
                            MySqlContainer.ConnectionString,
                            new MySqlServerVersion(new Version(8, 0, 40)));
                    });
                });
            });

        // Aplicar migrations
        using var scope = Factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<HomeBrokerDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public HomeBrokerDbContext GetDbContext()
    {
        var scope = Factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<HomeBrokerDbContext>();
    }

    public IServiceScope CreateScope()
    {
        return Factory.Services.CreateScope();
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await KafkaContainer.DisposeAsync();
        await MySqlContainer.DisposeAsync();
    }
}
