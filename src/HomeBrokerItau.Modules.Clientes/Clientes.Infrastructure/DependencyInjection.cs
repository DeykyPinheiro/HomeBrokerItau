using FluentValidation;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;
using HomeBrokerItau.Modules.Clientes.Application.Validators;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Contracts.Interfaces;
using HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence;
using HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddClientesModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ClientesDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IClienteQueryRepository, ClienteQueryRepository>();
        services.AddScoped<IContaGraficaRepository, ContaGraficaRepository>();
        services.AddScoped<ICustodiaFilhoteRepository, CustodiaFilhoteRepository>();
        services.AddScoped<IHistoricoAporteRepository, HistoricoAporteRepository>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<RealizarAdesaoCommand>();
        });

        services.AddValidatorsFromAssembly(typeof(RealizarAdesaoCommandValidator).Assembly);

        return services;
    }
}
