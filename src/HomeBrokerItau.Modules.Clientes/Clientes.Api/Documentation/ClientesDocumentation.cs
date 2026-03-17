using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HomeBrokerItau.Modules.Clientes.API.Documentation;

public static class ClientesDocumentation
{
    public static void Configure(SwaggerGenOptions options)
    {
        options.OperationFilterDescriptors.Add(new FilterDescriptor
        {
            Type = typeof(ClientesOperationFilter),
            Arguments = Array.Empty<object>()
        });
    }

    private sealed class ClientesOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var api = context.ApiDescription;
            var method = (api.HttpMethod ?? string.Empty).ToUpperInvariant();
            var path = "/" + (api.RelativePath ?? string.Empty).TrimStart('/');

            if (method == "POST" && path.Equals("/api/Clientes/adesao", StringComparison.OrdinalIgnoreCase))
            {
                operation.Summary = "Realiza a adesão de um novo cliente ao sistema.";
                operation.Description = string.Join(
                    "\n",
                    "Traceability:",
                    $"- Controller: `ClientesController.RealizarAdesao` (`HomeBrokerItau.Modules.Clientes/Clientes.Api/Controllers/ClientesController.cs`)",
                    "- Handler: `RealizarAdesaoCommandHandler`",
                    "- Services: `IClientesRepository`",
                    "",
                    "Fluxo:",
                    "- Recebe `RealizarAdesaoCommand` (CPF, nome, email, valor de aporte).",
                    "- Valida entrada (FluentValidation via pipeline MediatR).",
                    "- Verifica duplicidade de CPF e cria o cliente.",
                    "- Persiste e retorna `201 Created` com `AdesaoResponseDto`.",
                    "",
                    "Regras de negócio:",
                    "- (RN-001..RN-003) **DOCUMENTÁVEL SOMENTE NA FASE 2** (ver `docs/openapi/phase-2-analysis.md`).",
                    "",
                    "Validações:",
                    "- CPF obrigatório e com formato válido (11 dígitos, não repetido).",
                    "- Email obrigatório e válido.",
                    "- Valor mínimo de aporte mensal (>= 100).",
                    "",
                    "Efeitos colaterais:",
                    "- Persistência: criação de registro de cliente.",
                    "",
                    "Edge cases:",
                    "- CPF duplicado → `400` com `{ errors: [...] }`.",
                    "- JSON vazio/invalid model → `400` `application/problem+json` (ModelState).",
                    "- CPF inválido (FluentValidation) → `500` com corpo vazio (estado atual do Host)."
                );

                AddJsonRequestExample(operation, new OpenApiObject
                {
                    ["cpf"] = new OpenApiString("12345678909"),
                    ["nome"] = new OpenApiString("João da Silva"),
                    ["email"] = new OpenApiString("joao.silva@exemplo.com"),
                    ["valorAporteMensal"] = new OpenApiDouble(500.00)
                });

                AddJsonResponseExample(operation, "201", new OpenApiObject
                {
                    ["clienteId"] = new OpenApiLong(123),
                    ["nome"] = new OpenApiString("João da Silva"),
                    ["cpf"] = new OpenApiString("12345678909"),
                    ["email"] = new OpenApiString("joao.silva@exemplo.com"),
                    ["valorAporteMensal"] = new OpenApiDouble(500.00),
                    ["numeroContaGrafica"] = new OpenApiString("00012345-6"),
                    ["dataAdesao"] = new OpenApiString(DateTime.UtcNow.ToString("O")),
                    ["status"] = new OpenApiString("ATIVO")
                });

                AddJsonResponseExample(operation, "400", new OpenApiObject
                {
                    ["errors"] = new OpenApiArray
                    {
                        new OpenApiString("CPF já cadastrado"),
                    }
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

