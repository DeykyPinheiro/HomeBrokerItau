using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Testcontainers.Kafka;

namespace HomeBrokerItau.IntegrationTests.Fixtures;

public class KafkaTestContainer : IAsyncLifetime
{
    private KafkaContainer? _container;
    private IAdminClient? _adminClient;

    public string BootstrapServers => _container?.GetBootstrapAddress()
        ?? throw new InvalidOperationException("Container não inicializado");

    public async Task InitializeAsync()
    {
        _container = new KafkaBuilder()
            .WithImage("confluentinc/cp-kafka:7.5.0")
            .WithCleanUp(true)
            .WithAutoRemove(true)
            .Build();

        await _container.StartAsync();

        var adminConfig = new AdminClientConfig
        {
            BootstrapServers = BootstrapServers
        };
        _adminClient = new AdminClientBuilder(adminConfig).Build();

        await CriarTopicoAsync("ir-dedo-duro-test");
    }

    public async Task CriarTopicoAsync(string topicName, int partitions = 1, short replicationFactor = 1)
    {
        if (_adminClient == null)
            throw new InvalidOperationException("Admin client não inicializado");

        try
        {
            await _adminClient.CreateTopicsAsync(new[]
            {
                new TopicSpecification
                {
                    Name = topicName,
                    NumPartitions = partitions,
                    ReplicationFactor = replicationFactor
                }
            });
        }
        catch (CreateTopicsException ex) when (ex.Results[0].Error.Code == ErrorCode.TopicAlreadyExists)
        {
            // Tópico já existe, ignorar
        }
    }

    public IConsumer<string, string> CreateConsumer(string groupId, string topic)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = BootstrapServers,
            GroupId = groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(topic);
        return consumer;
    }

    public async Task<List<string>> ConsumeMessagesAsync(string topic, int maxMessages = 100, TimeSpan? timeout = null)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = BootstrapServers,
            GroupId = $"test-consumer-{Guid.NewGuid()}",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(topic);

        var messages = new List<string>();
        var cts = new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(30));

        try
        {
            while (messages.Count < maxMessages && !cts.Token.IsCancellationRequested)
            {
                var result = consumer.Consume(cts.Token);
                if (result?.Message?.Value != null)
                {
                    messages.Add(result.Message.Value);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Timeout esperado
        }

        return messages;
    }

    public async Task DisposeAsync()
    {
        _adminClient?.Dispose();

        if (_container != null)
        {
            await _container.StopAsync();
            await _container.DisposeAsync();
        }
    }
}
