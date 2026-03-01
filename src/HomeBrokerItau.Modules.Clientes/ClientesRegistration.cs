using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Clientes;

public static class ClientesRegistration
{
    public static IServiceCollection AddClientesModule(this IServiceCollection services)
    {
        return services;
    }
}
