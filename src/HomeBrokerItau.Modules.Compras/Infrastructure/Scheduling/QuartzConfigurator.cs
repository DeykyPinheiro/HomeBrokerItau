using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using HomeBrokerItau.Modules.Compras.Application.Jobs;
using HomeBrokerItau.Modules.Compras.Application.Scheduling;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Scheduling;

public static class QuartzConfigurator
{
    public static IServiceCollection AddQuartzScheduler(this IServiceCollection services, string connectionString)
    {
        services.AddQuartz(q =>
        {
            q.UsePersistentStore(store =>
            {
                store.UseNewtonsoftJsonSerializer();
                store.UseMySqlConnector(mysql =>
                {
                    mysql.ConnectionString = connectionString;
                    mysql.TablePrefix = "QRTZ_";
                });
            });

            q.AddJob<CompraProgramadaJob>(opts => opts
                .WithIdentity("CompraProgramadaJob")
                .StoreDurably()
                .Build());

            var timeZoneBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

            q.AddTrigger(opts => opts
                .ForJob("CompraProgramadaJob")
                .WithIdentity("CompraProgramadaTrigger-Dia5")
                .WithCronSchedule("0 0 10 5 * ?", cfg =>
                {
                    cfg.InTimeZone(timeZoneBrasilia);
                }));

            q.AddTrigger(opts => opts
                .ForJob("CompraProgramadaJob")
                .WithIdentity("CompraProgramadaTrigger-Dia15")
                .WithCronSchedule("0 0 10 15 * ?", cfg =>
                {
                    cfg.InTimeZone(timeZoneBrasilia);
                }));

            q.AddTrigger(opts => opts
                .ForJob("CompraProgramadaJob")
                .WithIdentity("CompraProgramadaTrigger-Dia25")
                .WithCronSchedule("0 0 10 25 * ?", cfg =>
                {
                    cfg.InTimeZone(timeZoneBrasilia);
                }));
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        services.AddSingleton<IJobFactory, JobFactory>();
        services.AddSingleton<IDiaUtilCalculator, DiaUtilCalculator>();
        services.AddScoped<ICompraScheduler, CompraScheduler>();

        return services;
    }
}
