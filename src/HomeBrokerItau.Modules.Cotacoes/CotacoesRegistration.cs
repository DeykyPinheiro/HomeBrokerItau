using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Application.Queries;
using HomeBrokerItau.Modules.Cotacoes.Application.Services;
using HomeBrokerItau.Modules.Cotacoes.Infrastructure.Persistence;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace HomeBrokerItau.Modules.Cotacoes;

public static class CotacoesRegistration
{
    public static IServiceCollection AddCotacoesModule(this IServiceCollection services)
    {
        // Registrar MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // Registrar serviços de aplicação
        services.AddScoped<ICotahistParser, CotahistParser>();
        services.AddScoped<ICotacaoRepository, CotacaoRepository>();

        return services;
    }
}