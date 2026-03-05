using FluentValidation;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;
using HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Cancelamento;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Application.Validators;
using HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence;
using HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Clientes;

public static class ClientesRegistration
{
    public static IServiceCollection AddClientesModule(this IServiceCollection services, string connectionString)
    {
        // DbContext
        services.AddDbContext<ClientesDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        // Repositories
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IContaGraficaRepository, ContaGraficaRepository>();
        services.AddScoped<ICustodiaFilhoteRepository, CustodiaFilhoteRepository>();
        services.AddScoped<IHistoricoAporteRepository, HistoricoAporteRepository>();

        // MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<RealizarAdesaoCommand>();
        });

        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<RealizarAdesaoCommandValidator>();

        return services;
    }
}
