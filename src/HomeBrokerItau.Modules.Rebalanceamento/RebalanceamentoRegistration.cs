using FluentValidation;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Kafka;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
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

        // Application Services
        services.AddScoped<ICalculadoraIrVendaService, CalculadoraIrVendaService>();

        // Repositories
        services.AddScoped<IRebalanceamentoRepository, RebalanceamentoRepository>();

        // Kafka Producer
        services.AddScoped<IIrVendaProducer, IrVendaProducer>();

        return services;
    }
}
