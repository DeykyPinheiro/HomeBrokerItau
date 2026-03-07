using HomeBrokerItau.Modules.Compras.Application.Services;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using HomeBrokerItau.Modules.Compras.Infrastructure.Configuration;
using HomeBrokerItau.Modules.Compras.Infrastructure.Kafka;
using HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Repositories;
using HomeBrokerItau.Modules.Compras.Infrastructure.Scheduling;
using HomeBrokerItau.Modules.Compras.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace HomeBrokerItau.Modules.Compras;

public static class ComprasRegistration
{
    public static IServiceCollection AddComprasModule(
        this IServiceCollection services,
        IConfiguration configuration,
        string connectionString)
    {
        services.AddQuartzScheduler(connectionString);
        services.AddScoped<ICompraProgramadaRepository, CompraProgramadaRepository>();
        services.AddScoped<ICustodiaMasterRepository, CustodiaMasterRepository>();
        services.AddScoped<ICustodiaFilhoteRepository, CustodiaFilhoteRepository>();

        services.AddScoped<IScheduler>(sp =>
        {
            var factory = sp.GetRequiredService<ISchedulerFactory>();
            return factory.GetScheduler().GetAwaiter().GetResult();
        });

        // Controllers do módulo
        services.AddControllers()
            .AddApplicationPart(typeof(ComprasRegistration).Assembly);

        // Services de IR Dedo-Duro
        services.Configure<KafkaSettings>(configuration.GetSection("Kafka"));
        services.AddScoped<ICalculadoraIrService, CalculadoraIrService>();
        services.AddScoped<IIrDedoDuroService, IrDedoDuroService>();
        services.AddScoped<IIrDedoDuroProducer, IrDedoDuroProducer>();

        // Services de Consolidação e Proporção
        services.AddScoped<ICompraConsolidadoraService, CompraConsolidadoraService>();
        services.AddScoped<ICalculadoraProporcaoService, CalculadoraProporcaoService>();
        services.AddScoped<IDistribuidorProporcionalService, DistribuidorProporcionalService>();

        // Services de Execução de Compra (Tarefa 2.8)
        services.AddScoped<ICalculadoraQuantidadeService, CalculadoraQuantidadeService>();
        services.AddScoped<ISeparadorLoteService, SeparadorLoteService>();
        services.AddScoped<IExecutorCompraService, ExecutorCompraService>();
        services.AddScoped<ICotacaoProvider, CotacaoProvider>();
        services.AddScoped<IResiduoCalculator, ResiduoCalculator>();

        // Services de Distribuição
        services.AddScoped<ICalculadoraPrecoMedioService, CalculadoraPrecoMedioService>();
        services.AddScoped<IDistribuidorCustodiaService, DistribuidorCustodiaService>();

        return services;
    }
}