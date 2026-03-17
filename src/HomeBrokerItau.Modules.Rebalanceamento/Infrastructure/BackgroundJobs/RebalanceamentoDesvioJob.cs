using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorDesvioProporcao;
using MediatR;
using Microsoft.Extensions.Logging;
using Quartz;

namespace HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.BackgroundJobs;

[DisallowConcurrentExecution]
public class RebalanceamentoDesvioJob : IJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<RebalanceamentoDesvioJob> _logger;

    public RebalanceamentoDesvioJob(IMediator mediator, ILogger<RebalanceamentoDesvioJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Iniciando job de rebalanceamento por desvio de proporção - {DataHora}", DateTime.UtcNow);

        try
        {
            decimal limiar = 5.0m;
            if (context.JobDetail?.JobDataMap != null
                && context.JobDetail.JobDataMap.TryGetValue("LimiarDesvioPercentual", out var limiarObj))
            {
                if (limiarObj is string limiarStr && decimal.TryParse(limiarStr, out var limiarParsed))
                {
                    limiar = limiarParsed;
                }
            }

            var command = new RebalancearPorDesvioProporcaoCommand
            {
                ClienteId = null, // Todos os clientes
                LimiarDesvioPercentual = limiar,
                DataReferencia = DateTime.Today
            };

            var resultado = await _mediator.Send(command, context.CancellationToken);

            if (resultado.IsSuccess)
            {
                var stats = resultado.Value!;
                _logger.LogInformation(
                    "Job de rebalanceamento concluído. Analisados: {Analisados}, Rebalanceados: {Rebalanceados}, Sem desvio: {SemDesvio}, Valor Vendas: {ValorVendas:C}, Valor IR: {ValorIr:C}",
                    stats.TotalClientesAnalisados,
                    stats.TotalClientesRebalanceados,
                    stats.TotalClientesSemDesvio,
                    stats.ValorTotalVendas,
                    stats.ValorTotalIr);
            }
            else
            {
                _logger.LogError("Falha no job de rebalanceamento: {Erros}", string.Join(", ", resultado.Errors));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado no job de rebalanceamento por desvio");
            throw;
        }
    }
}
