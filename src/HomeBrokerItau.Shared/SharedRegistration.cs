using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Shared;

public static class SharedRegistration
{
    public static IServiceCollection AddSharedModule(this IServiceCollection services)
    {
        return services;
    }
}
