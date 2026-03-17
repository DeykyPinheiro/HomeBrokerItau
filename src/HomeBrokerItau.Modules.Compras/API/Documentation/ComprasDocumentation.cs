using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HomeBrokerItau.Modules.Compras.API.Documentation;

public static class ComprasDocumentation
{
    public static void Configure(SwaggerGenOptions options)
    {
        options.OperationFilterDescriptors.Add(new FilterDescriptor
        {
            Type = typeof(ComprasOperationFilter),
            Arguments = Array.Empty<object>()
        });
    }

    private sealed class ComprasOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var api = context.ApiDescription;
            var method = (api.HttpMethod ?? string.Empty).ToUpperInvariant();
            var path = "/" + (api.RelativePath ?? string.Empty).TrimStart('/');

            if (method == "POST" && path.Equals("/api/admin/compras/executar", StringComparison.OrdinalIgnoreCase))
            {
                operation.Summary = "Dispara manualmente a execução do fluxo de compra programada para uma data.";
                operation.Description = string.Join(
                    "\n",
                    "Traceability:",
                    $"- Controller: `AdminComprasController.ExecutarCompraManual` (`HomeBrokerItau.Modules.Compras/API/Controllers/AdminComprasController.cs`)",
                    "- Handler: `ExecutarCompraManualCommandHandler` (encadeia `ExecutarCompraProgramadaCommand`)",
                    "- Services: `ICompraProgramadaRepository` (idempotência) + fluxo programado",
                    "",
                    "Fluxo:",
                    "- Recebe `ExecutarCompraManualRequestDto` com `DataReferencia` opcional (default = hoje).",
                    "- Verifica idempotência por data.",
                    "- Se não executou, delega para o fluxo programado.",
                    "",
                    "Validações:",
                    "- `DataReferencia` é opcional; não há validação adicional no request DTO.",
                    "",
                    "Efeitos colaterais:",
                    "- Pode executar todo o pipeline de compra programada (persistências e integrações do módulo de Compras).",
                    "",
                    "Edge cases (realidade atual):",
                    "- Já executado na data → `200` com payload `Status = \"JA_EXECUTADO\"`.",
                    "- Falha no fluxo programado → `200` com payload `Status = \"ERRO\"` (sem `IsFailure` no resultado do endpoint).",
                    "- Exceção não tratada → `500` (payload não confirmado).",
                    "",
                    "⚠️ INCONSISTÊNCIA IDENTIFICADA:",
                    "- O controller contém lógica de `Conflict(...)` baseada em `resultado.IsFailure`, mas o handler tende a devolver `Result.Success(...)` mesmo para erro/duplicidade."
                );

                AddJsonRequestExample(operation, new OpenApiObject
                {
                    ["dataReferencia"] = new OpenApiString(DateTime.UtcNow.Date.ToString("yyyy-MM-dd"))
                });

                AddJsonResponseExample(operation, "200", new OpenApiObject
                {
                    ["status"] = new OpenApiString("SUCESSO"),
                    ["mensagem"] = new OpenApiString("Execução iniciada/concluída conforme fluxo programado.")
                });
            }
        }

        private static void AddJsonRequestExample(OpenApiOperation operation, IOpenApiAny example)
        {
            if (operation.RequestBody?.Content == null)
                return;

            if (operation.RequestBody.Content.TryGetValue("application/json", out var mediaType))
            {
                mediaType.Example = example;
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

