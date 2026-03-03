using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Application.Queries;
using HomeBrokerItau.Modules.Cotacoes.Application.Services;
using HomeBrokerItau.Modules.Cotacoes.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.Modules.Cotacoes;

public static class CotacoesRegistration
{
    public static IServiceCollection AddCotacoesModule(this IServiceCollection services)
    {
        // Registrar serviços de aplicação
        services.AddScoped<ICotahistParser, CotahistParser>();
        services.AddScoped<ICotacaoRepository, CotacaoRepository>();

        return services;
    }

    public static IEndpointRouteBuilder MapCotacoesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/cotacoes")
            .WithTags("Cotações")
            .WithOpenApi();

        // GET /api/cotacoes/{ticker} - Obter cotação por ticker
        group.MapGet("{ticker}", async (
            string ticker,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var query = new ObterCotacaoPorTickerQuery(ticker);
            var cotacao = await mediator.Send(query, cancellationToken);

            return cotacao is null 
                ? Results.NotFound(new { message = $"Cotação não encontrada para o ticker: {ticker}" })
                : Results.Ok(cotacao);
        })
        .WithName("ObterCotacaoPorTicker")
        .WithSummary("Obtém a última cotação disponível para um ticker específico")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // GET /api/cotacoes - Listar cotações por data
        group.MapGet("", async (
            DateTime? data,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var query = new ListarCotacoesPorDataQuery(data);
            var cotacoes = await mediator.Send(query, cancellationToken);

            return Results.Ok(cotacoes);
        })
        .WithName("ListarCotacoesPorData")
        .WithSummary("Lista cotações por data (ou últimas disponíveis se não informada)")
        .Produces(StatusCodes.Status200OK);

        return endpoints;
    }
}