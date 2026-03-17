using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HomeBrokerItau.Modules.Rebalanceamento.API.Documentation;

public static class RebalanceamentoDocumentation
{
    public static void Configure(SwaggerGenOptions options)
    {
        options.OperationFilterDescriptors.Add(new FilterDescriptor
        {
            Type = typeof(RebalanceamentoOperationFilter),
            Arguments = Array.Empty<object>()
        });
    }

    private sealed class RebalanceamentoOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var api = context.ApiDescription;
            var method = (api.HttpMethod ?? string.Empty).ToUpperInvariant();
            var path = "/" + (api.RelativePath ?? string.Empty).TrimStart('/');

            if (method == "POST" && path.Equals("/api/admin/rebalanceamento/executar", StringComparison.OrdinalIgnoreCase))
            {
                operation.Summary = "Executa rebalanceamento por desvio de proporção para um ou mais clientes.";
                operation.Description = string.Join(
                    "\n",
                    "Traceability:",
                    $"- Controller: `RebalanceamentoController.ExecutarRebalanceamento` (`HomeBrokerItau.Modules.Rebalanceamento/API/Controllers/RebalanceamentoController.cs`)",
                    "- Handler: `RebalancearPorDesvioProporcaoCommandHandler`",
                    "- Services: repositórios/serviços do módulo (cesta, clientes, custódia, cotações)",
                    "",
                    "Fluxo:",
                    "- Recebe `RebalancearPorDesvioProporcaoCommand` no body.",
                    "- Processa desvios e tenta executar ordens conforme regra interna do módulo.",
                    "",
                    "Erros reais:",
                    "- Falhas do fluxo retornam `400` com `result.Errors`.",
                    "- Exceções por cliente podem ser logadas e o loop continua (sucesso parcial)."
                );

                AddJsonResponseExample(operation, "200", new OpenApiObject
                {
                    ["totalClientesProcessados"] = new OpenApiInteger(1),
                    ["clientes"] = new OpenApiArray
                    {
                        new OpenApiObject
                        {
                            ["clienteId"] = new OpenApiLong(123),
                            ["desvios"] = new OpenApiArray()
                        }
                    }
                });
            }

            if (method == "GET" && path.Equals("/api/admin/rebalanceamento/desvios/{clienteId}", StringComparison.OrdinalIgnoreCase))
            {
                operation.Summary = "Consulta desvios de proporção de um cliente em relação à cesta ativa.";
                operation.Description = string.Join(
                    "\n",
                    "Traceability:",
                    $"- Controller: `RebalanceamentoController.ConsultarDesvios` (`HomeBrokerItau.Modules.Rebalanceamento/API/Controllers/RebalanceamentoController.cs`)",
                    "- Handler: `ConsultarDesviosProporcaoQueryHandler`",
                    "",
                    "Fluxo:",
                    "- Recebe `clienteId` via route e `limiarDesvioPercentual` via query (default 5.0).",
                    "- Retorna lista (pode ser vazia).",
                    "",
                    "Erros reais:",
                    "- Falha → `400` com `result.Errors`.",
                    "- Carteira vazia → `200` com `[]`."
                );

                AddJsonResponseExample(operation, "200", new OpenApiArray());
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

