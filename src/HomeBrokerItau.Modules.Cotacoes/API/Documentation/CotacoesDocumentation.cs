using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HomeBrokerItau.Modules.Cotacoes.API.Documentation;

public static class CotacoesDocumentation
{
    public static void Configure(SwaggerGenOptions options)
    {
        options.OperationFilterDescriptors.Add(new FilterDescriptor
        {
            Type = typeof(CotacoesOperationFilter),
            Arguments = Array.Empty<object>()
        });
    }

    private sealed class CotacoesOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var api = context.ApiDescription;
            var method = (api.HttpMethod ?? string.Empty).ToUpperInvariant();
            var path = "/" + (api.RelativePath ?? string.Empty).TrimStart('/');

            if (method == "GET" && path.Equals("/api/Cotacoes/{ticker}", StringComparison.OrdinalIgnoreCase))
            {
                operation.Summary = "Obtém a cotação mais recente disponível para um ticker.";
                operation.Description = string.Join(
                    "\n",
                    "Traceability:",
                    $"- Controller: `CotacoesController.ObterPorTicker` (`HomeBrokerItau.Modules.Cotacoes/API/Controllers/CotacoesController.cs`)",
                    "- Handler: `ObterCotacaoPorTickerQueryHandler`",
                    "- Services: fonte de cotações do módulo (infra/repositório)",
                    "",
                    "Fluxo:",
                    "- Recebe `{ticker}` via route.",
                    "- Dispara `ObterCotacaoPorTickerQuery` via MediatR.",
                    "- Se não encontrar, retorna `404` com `{ message: ... }`.",
                    "",
                    "Edge cases:",
                    "- Ticker inexistente → `404` com objeto `{ message }`."
                );

                AddJsonResponseExample(operation, "200", new OpenApiObject
                {
                    ["ticker"] = new OpenApiString("ITUB4"),
                    ["data"] = new OpenApiString(DateTime.UtcNow.Date.ToString("yyyy-MM-dd")),
                    ["preco"] = new OpenApiDouble(32.15)
                });

                AddJsonResponseExample(operation, "404", new OpenApiObject
                {
                    ["message"] = new OpenApiString("Cotação não encontrada para o ticker: ITUB4")
                });
            }
        }

        private static void AddJsonResponseExample(OpenApiOperation operation, string statusCode, IOpenApiAny example)
        {
            if (!operation.Responses.TryGetValue(statusCode, out var response))
                return;

            if (response.Content != null && response.Content.TryGetValue("application/json", out var mediaType))
            {
                mediaType.Example = example;
            }
        }
    }
}

