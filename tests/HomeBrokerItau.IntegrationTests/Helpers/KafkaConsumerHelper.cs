using Confluent.Kafka;

namespace HomeBrokerItau.IntegrationTests.Helpers;

public class KafkaConsumerHelper : IDisposable
{
    private readonly IConsumer<string, string> _consumer;
    private readonly string _topic;

    public KafkaConsumerHelper(string bootstrapServers, string topic, string groupId)
    {
        _topic = topic;

        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = $"{groupId}-{Guid.NewGuid()}",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            SessionTimeoutMs = 6000,
            MaxPollIntervalMs = 10000
        };

        _consumer = new ConsumerBuilder<string, string>(config).Build();
        _consumer.Subscribe(topic);
    }

    public async Task<List<string>> ConsumeAsync(int maxMessages = 100, TimeSpan? timeout = null)
    {
        var messages = new List<string>();
        var cts = new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(30));

        try
        {
            while (messages.Count < maxMessages && !cts.Token.IsCancellationRequested)
            {
                var result = _consumer.Consume(cts.Token);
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

    public void Dispose()
    {
        _consumer.Close();
        _consumer.Dispose();
    }
}
