using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.IR;

public static class IRRegistration
{
    public static IServiceCollection AddIRModule(this IServiceCollection services)
    {
        return services;
    }
}
