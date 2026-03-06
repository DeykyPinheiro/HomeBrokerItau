using System.Text.Json;
using Confluent.Kafka;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Infrastructure.Configuration;
using HomeBrokerItau.Modules.Compras.Infrastructure.Kafka.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Kafka;

public class IrDedoDuroProducer : IIrDedoDuroProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaSettings _settings;
    private readonly ILogger<IrDedoDuroProducer> _logger;
    private bool _disposed;

    public IrDedoDuroProducer(
        IOptions<KafkaSettings> options,
        ILogger<IrDedoDuroProducer> logger)
    {
        _settings = options.Value;
        _logger = logger;

        var config = new ProducerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            Acks = Acks.Leader,
            EnableIdempotence = true,
            CompressionType = CompressionType.Snappy
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task ProduceAsync(IrDedoDuroDto dto, CancellationToken cancellationToken)
    {
        var correlationId = Guid.NewGuid().ToString();

        _logger.LogInformation(
            "Publicando IR no Kafka: {Topic}, Cliente: {ClienteId}",
            _settings.IrDedoDuroTopic, dto.ClienteId);

        var message = new IrDedoDuroMessage
        {
            ClienteId = dto.ClienteId,
            Cpf = dto.Cpf,
            Ticker = dto.Ticker,
            TipoOperacao = dto.TipoOperacao,
            Quantidade = dto.Quantidade,
            PrecoUnitario = dto.PrecoUnitario,
            ValorOperacao = dto.ValorOperacao,
            Aliquota = dto.Aliquota,
            ValorIR = dto.ValorIR,
            DataOperacao = dto.DataOperacao
        };

        var json = JsonSerializer.Serialize(message, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var kafkaMessage = new Message<string, string>
        {
            Key = dto.ClienteId.ToString(),
            Value = json,
            Headers = new Headers
            {
                { "correlation-id", System.Text.Encoding.UTF8.GetBytes(correlationId) },
                { "message-type", System.Text.Encoding.UTF8.GetBytes("IR_DEDO_DURO") }
            }
        };

        var tentativas = 0;
        var delayMs = _settings.RetryBackoffMs;

        while (tentativas < _settings.RetryCount)
        {
            try
            {
                var result = await _producer.ProduceAsync(
                    _settings.IrDedoDuroTopic,
                    kafkaMessage,
                    cancellationToken);

                _logger.LogInformation(
                    "IR publicado com sucesso. Offset: {Offset}, Partition: {Partition}",
                    result.Offset, result.Partition);

                return;
            }
            catch (ProduceException<string, string> ex)
            {
                tentativas++;

                if (tentativas >= _settings.RetryCount)
                {
                    _logger.LogError(ex,
                        "Falha ao publicar IR no Kafka após {Tentativas} tentativas. Cliente: {ClienteId}, Ticker: {Ticker}",
                        tentativas, dto.ClienteId, dto.Ticker);
                    return;
                }

                _logger.LogWarning(
                    "Falha ao publicar IR no Kafka (tentativa {Tentativa}/{Total}). Retry em {DelayMs}ms. Erro: {Erro}",
                    tentativas, _settings.RetryCount, delayMs, ex.Error.Reason);

                await Task.Delay(delayMs, cancellationToken);
                delayMs *= 2; // Backoff exponencial: 1s, 2s, 4s
            }
            catch (Exception ex)
            {
                tentativas++;

                if (tentativas >= _settings.RetryCount)
                {
                    _logger.LogError(ex,
                        "Falha ao publicar IR no Kafka após {Tentativas} tentativas. Cliente: {ClienteId}, Ticker: {Ticker}",
                        tentativas, dto.ClienteId, dto.Ticker);
                    return;
                }

                _logger.LogWarning(
                    "Falha ao publicar IR no Kafka (tentativa {Tentativa}/{Total}). Retry em {DelayMs}ms. Erro: {Erro}",
                    tentativas, _settings.RetryCount, delayMs, ex.Message);

                await Task.Delay(delayMs, cancellationToken);
                delayMs *= 2;
            }
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _producer?.Flush(TimeSpan.FromSeconds(10));
            _producer?.Dispose();
            _disposed = true;
        }
    }
}
