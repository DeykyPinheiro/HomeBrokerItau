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

        // Services de IR Dedo-Duro
        services.Configure<KafkaSettings>(configuration.GetSection("Kafka"));
        services.AddScoped<ICalculadoraIrService, CalculadoraIrService>();
        services.AddScoped<IIrDedoDuroService, IrDedoDuroService>();
        services.AddScoped<IIrDedoDuroProducer, IrDedoDuroProducer>();

        // Services existentes
        services.AddScoped<ICalculadoraPrecoMedioService, CalculadoraPrecoMedioService>();
        services.AddScoped<IDistribuidorCustodiaService, DistribuidorCustodiaService>();

        return services;
    }
}
