namespace HomeBrokerItau.Modules.Compras.Infrastructure.Configuration;

public class KafkaSettings
{
    public string BootstrapServers { get; set; } = "localhost:9092";
    public string IrDedoDuroTopic { get; set; } = "ir-dedo-duro";
    public int RetryCount { get; set; } = 3;
    public int RetryBackoffMs { get; set; } = 1000;
}
