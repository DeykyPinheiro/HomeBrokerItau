using MediatR;
using Quartz;
using Microsoft.Extensions.Logging;
using HomeBrokerItau.Modules.Compras.Application.Commands;

namespace HomeBrokerItau.Modules.Compras.Application.Jobs;

[DisallowConcurrentExecution]
public class CompraProgramadaJob : IJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<CompraProgramadaJob> _logger;

    public CompraProgramadaJob(IMediator mediator, ILogger<CompraProgramadaJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var correlationId = Guid.NewGuid().ToString();
        var dataReferencia = DateTime.Now.Date;

        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Iniciando job de compra programada para {DataReferencia}",
            correlationId, dataReferencia);

        try
        {
            var command = new ExecutarCompraProgramadaCommand
            {
                DataReferencia = dataReferencia,
                CorrelationId = correlationId
            };

            var resultado = await _mediator.Send(command, context.CancellationToken);

            if (resultado.IsSuccess)
            {
                _logger.LogInformation(
                    "[CorrelationId: {CorrelationId}] Job concluído. Clientes processados: {TotalClientes}",
                    correlationId, resultado.Value?.TotalClientes ?? 0);
            }
            else
            {
                _logger.LogWarning(
                    "[CorrelationId: {CorrelationId}] Job concluído com erros: {Erros}",
                    correlationId, string.Join(", ", resultado.Errors));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "[CorrelationId: {CorrelationId}] Erro ao executar compra programada",
                correlationId);

            throw new JobExecutionException(ex, false);
        }
    }
}
