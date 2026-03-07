using HomeBrokerItau.Modules.Custodia.Application.Interfaces;
using HomeBrokerItau.Modules.Custodia.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Custodia;

public static class CustodiaRegistration
{
    public static IServiceCollection AddCustodiaModule(this IServiceCollection services)
    {
        services.AddScoped<ICustodiaFilhoteRepository, CustodiaFilhoteRepository>();
        return services;
    }
}
