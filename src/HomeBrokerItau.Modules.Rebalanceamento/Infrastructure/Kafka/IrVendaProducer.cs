using System.Text.Json;
using Confluent.Kafka;
using HomeBrokerItau.Modules.Compras.Infrastructure.Configuration;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Kafka;

public class IrVendaProducer : IIrVendaProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaSettings _settings;
    private readonly ILogger<IrVendaProducer> _logger;
    private bool _disposed;

    public IrVendaProducer(
        IOptions<KafkaSettings> options,
        ILogger<IrVendaProducer> logger)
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

    public async Task ProduceAsync(IrVendaDto dto, CancellationToken cancellationToken)
    {
        var correlationId = Guid.NewGuid().ToString();

        _logger.LogInformation(
            "Publicando IR de venda no Kafka: {Topic}, Cliente: {ClienteId}",
            "ir-venda", dto.ClienteId);

        var message = new IrVendaMessage
        {
            Tipo = "IR_VENDA",
            ClienteId = dto.ClienteId,
            Cpf = dto.Cpf,
            MesReferencia = dto.MesReferencia,
            TotalVendasMes = dto.TotalVendasMes,
            LucroLiquido = dto.LucroLiquido,
            Aliquota = dto.Aliquota,
            ValorIR = dto.ValorIR,
            Detalhes = dto.Detalhes.Select(d => new IrVendaDetalheMessage
            {
                Ticker = d.Ticker,
                Quantidade = d.Quantidade,
                PrecoVenda = d.PrecoVenda,
                PrecoMedio = d.PrecoMedio,
                Lucro = d.Lucro
            }).ToList(),
            DataCalculo = DateTime.UtcNow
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
                { "message-type", System.Text.Encoding.UTF8.GetBytes("IR_VENDA") }
            }
        };

        var tentativas = 0;
        var delayMs = _settings.RetryBackoffMs;

        while (tentativas < _settings.RetryCount)
        {
            try
            {
                var result = await _producer.ProduceAsync(
                    "ir-venda",
                    kafkaMessage,
                    cancellationToken);

                _logger.LogInformation(
                    "IR de venda publicado com sucesso. Offset: {Offset}, Partition: {Partition}",
                    result.Offset, result.Partition);

                return;
            }
            catch (ProduceException<string, string> ex)
            {
                tentativas++;

                if (tentativas >= _settings.RetryCount)
                {
                    _logger.LogError(ex,
                        "Falha ao publicar IR de venda no Kafka após {Tentativas} tentativas. Cliente: {ClienteId}",
                        tentativas, dto.ClienteId);
                    return;
                }

                _logger.LogWarning(
                    "Tentativa {Tentativa} falhou ao publicar IR de venda. Aguardando {DelayMs}ms...",
                    tentativas, delayMs);

                await Task.Delay(delayMs, cancellationToken);
                delayMs *= 2;
            }
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _producer?.Dispose();
            _disposed = true;
        }
    }
}

public class IrVendaMessage
{
    public string Tipo { get; set; } = string.Empty;
    public long ClienteId { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string MesReferencia { get; set; } = string.Empty;
    public decimal TotalVendasMes { get; set; }
    public decimal LucroLiquido { get; set; }
    public decimal Aliquota { get; set; }
    public decimal ValorIR { get; set; }
    public List<IrVendaDetalheMessage> Detalhes { get; set; } = new();
    public DateTime DataCalculo { get; set; }
}

public class IrVendaDetalheMessage
{
    public string Ticker { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal PrecoVenda { get; set; }
    public decimal PrecoMedio { get; set; }
    public decimal Lucro { get; set; }
}
