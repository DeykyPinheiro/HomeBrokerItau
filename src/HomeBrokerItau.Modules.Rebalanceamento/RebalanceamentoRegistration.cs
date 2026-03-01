using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Rebalanceamento;

public static class RebalanceamentoRegistration
{
    public static IServiceCollection AddRebalanceamentoModule(this IServiceCollection services)
    {
        return services;
    }
}
