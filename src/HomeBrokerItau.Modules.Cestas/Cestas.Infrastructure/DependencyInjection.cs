using FluentValidation;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Application.Validators;
using HomeBrokerItau.Modules.Cestas.Contracts.Interfaces;
using HomeBrokerItau.Modules.Cestas.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Cestas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCestasModule(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(HomeBrokerItau.Modules.Cestas.Application.Interfaces.ICestaRepository).Assembly));
        services.AddValidatorsFromAssemblyContaining<CadastrarCestaCommandValidator>();
        services.AddScoped<ICestaRepository, CestaRepository>();
        services.AddScoped<ICestaQueryRepository, CestaQueryRepository>();
        return services;
    }
}
