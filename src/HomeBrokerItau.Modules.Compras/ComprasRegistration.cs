using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Repositories;
using HomeBrokerItau.Modules.Compras.Infrastructure.Scheduling;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Compras;

public static class ComprasRegistration
{
    public static IServiceCollection AddComprasModule(this IServiceCollection services, string connectionString)
    {
        services.AddQuartzScheduler(connectionString);
        services.AddScoped<ICompraProgramadaRepository, CompraProgramadaRepository>();

        return services;
    }
}
