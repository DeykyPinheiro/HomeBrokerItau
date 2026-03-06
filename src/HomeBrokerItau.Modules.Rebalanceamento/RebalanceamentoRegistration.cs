using FluentValidation;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.BackgroundJobs;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Kafka;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using System.Reflection;

namespace HomeBrokerItau.Modules.Rebalanceamento;

public static class RebalanceamentoRegistration
{
    public static IServiceCollection AddRebalanceamentoModule(this IServiceCollection services)
    {
        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Domain Services
        services.AddScoped<ICalculadoraRebalanceamentoService, CalculadoraRebalanceamentoService>();
        services.AddScoped<IAnalisadorDesvioProporcaoService, AnalisadorDesvioProporcaoService>();

        // Application Services
        services.AddScoped<ICalculadoraIrVendaService, CalculadoraIrVendaService>();

        // Repositories
        services.AddScoped<IRebalanceamentoRepository, RebalanceamentoRepository>();
        services.AddScoped<IRebalanceamentoDesvioRepository, RebalanceamentoDesvioRepository>();

        // Kafka Producer
        services.AddScoped<IIrVendaProducer, IrVendaProducer>();

        return services;
    }

    public static IServiceCollection AddRebalanceamentoJobs(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            // Job de rebalanceamento por desvio de proporção - executa diariamente às 18:00
            q.AddJob<RebalanceamentoDesvioJob>(opts => opts
                .WithIdentity("RebalanceamentoDesvioJob")
                .UsingJobData("LimiarDesvioPercentual", "5.0"));

            q.AddTrigger(opts => opts
                .ForJob("RebalanceamentoDesvioJob")
                .WithIdentity("RebalanceamentoDesvioTrigger")
                .WithCronSchedule("0 0 18 ? * MON-FRI")); // Dias úteis às 18:00
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
