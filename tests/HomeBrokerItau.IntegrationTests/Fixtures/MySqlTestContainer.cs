using Testcontainers.MySql;

namespace HomeBrokerItau.IntegrationTests.Fixtures;

public class MySqlTestContainer : IAsyncLifetime
{
    private MySqlContainer? _container;

    public string ConnectionString => _container?.GetConnectionString()
        ?? throw new InvalidOperationException("Container não inicializado");

    public int Port => _container?.GetMappedPublicPort(3306)
        ?? throw new InvalidOperationException("Container não inicializado");

    public async Task InitializeAsync()
    {
        _container = new MySqlBuilder()
            .WithDatabase("homebroker_test")
            .WithUsername("test")
            .WithPassword("test")
            .WithImage("mysql:8.0")
            .WithCleanUp(true)
            .WithAutoRemove(true)
            .Build();

        await _container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container != null)
        {
            await _container.StopAsync();
            await _container.DisposeAsync();
        }
    }
}
