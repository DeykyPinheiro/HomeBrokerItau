using Quartz;
using HomeBrokerItau.Modules.Compras.Application.Jobs;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Application.Scheduling;

public class CompraScheduler : ICompraScheduler
{
    private readonly IScheduler _scheduler;
    private readonly IDiaUtilCalculator _diaUtilCalculator;
    private readonly ILogger<CompraScheduler> _logger;

    private static readonly TimeZoneInfo TimeZoneBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
    private const string JobKeyName = "CompraProgramadaJob";

    public CompraScheduler(IScheduler scheduler, IDiaUtilCalculator diaUtilCalculator, ILogger<CompraScheduler> logger)
    {
        _scheduler = scheduler;
        _diaUtilCalculator = diaUtilCalculator;
        _logger = logger;
    }

    public async Task AgendarComprasProgramadasAsync()
    {
        _logger.LogInformation("Iniciando agendamento de compras programadas");

        var jobKey = new JobKey(JobKeyName);

        var job = JobBuilder.Create<CompraProgramadaJob>()
            .WithIdentity(jobKey)
            .StoreDurably()
            .Build();

        await _scheduler.AddJob(job, true);

        await CriarTriggerParaDia(5, "Dia5");
        await CriarTriggerParaDia(15, "Dia15");
        await CriarTriggerParaDia(25, "Dia25");

        _logger.LogInformation("Agendamento de compras programadas concluído");
    }

    private async Task CriarTriggerParaDia(int diaBase, string identificador)
    {
        var triggerKey = new TriggerKey($"CompraProgramadaTrigger-{identificador}");

        var proximaData = _diaUtilCalculator.CalcularProximaDataExecucao(diaBase);

        _logger.LogInformation(
            "Próxima execução agendada para {Identificador}: {ProximaData}",
            identificador, proximaData);

        var trigger = TriggerBuilder.Create()
            .WithIdentity(triggerKey)
            .ForJob(JobKeyName)
            .WithCronSchedule($"0 0 10 {diaBase} * ?", cfg =>
            {
                cfg.InTimeZone(TimeZoneBrasilia);
            })
            .UsingJobData("DiaBase", diaBase)
            .Build();

        await _scheduler.ScheduleJob(trigger);
    }

    public async Task AgendarJobImediatoAsync(DateTime dataExecucao)
    {
        var triggerKey = new TriggerKey($"CompraProgramadaTrigger-Imediato-{Guid.NewGuid()}");

        var trigger = TriggerBuilder.Create()
            .WithIdentity(triggerKey)
            .ForJob(JobKeyName)
            .StartAt(dataExecucao)
            .UsingJobData("DataExecucao", dataExecucao.ToString("O"))
            .Build();

        await _scheduler.ScheduleJob(trigger);

        _logger.LogInformation("Job imediato agendado para {DataExecucao}", dataExecucao);
    }
}
