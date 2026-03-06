using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Compras;

public static class ComprasRegistration
{
    public static IServiceCollection AddComprasModule(this IServiceCollection services)
    {
        return services;
    }
}