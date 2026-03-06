using FluentValidation;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Application.Validators;
using HomeBrokerItau.Modules.Cestas.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace HomeBrokerItau.Modules.Cestas;

public static class CestasRegistration
{
    public static IServiceCollection AddCestasModule(this IServiceCollection services)
    {
        // Registrar MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // Registrar FluentValidation
        services.AddValidatorsFromAssemblyContaining<CadastrarCestaCommandValidator>();

        // Registrar Repositories
        services.AddScoped<ICestaRepository, CestaRepository>();

        return services;
    }
}