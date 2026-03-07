using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Distribuicao;

public static class DistribuicaoRegistration
{
    public static IServiceCollection AddDistribuicaoModule(this IServiceCollection services)
    {
        return services;
    }
}
