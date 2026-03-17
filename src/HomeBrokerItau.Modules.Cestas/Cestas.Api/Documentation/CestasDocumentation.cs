using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HomeBrokerItau.Modules.Cestas.API.Documentation;

public static class CestasDocumentation
{
    public static void Configure(SwaggerGenOptions options)
    {
        options.OperationFilterDescriptors.Add(new FilterDescriptor
        {
            Type = typeof(CestasOperationFilter),
            Arguments = Array.Empty<object>()
        });
    }

    private sealed class CestasOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var api = context.ApiDescription;
            var method = (api.HttpMethod ?? string.Empty).ToUpperInvariant();
            var path = "/" + (api.RelativePath ?? string.Empty).TrimStart('/');

            if (method == "POST" && path.Equals("/api/Cestas", StringComparison.OrdinalIgnoreCase))
            {
                operation.Summary = "Cadastra uma nova cesta (conjunto de ativos e percentuais).";
                operation.Description = string.Join(
                    "\n",
                    "Traceability:",
                    $"- Controller: `CestasController.Cadastrar` (`HomeBrokerItau.Modules.Cestas/Cestas.Api/Controllers/CestasController.cs`)",
                    "- Handler: `CadastrarCestaCommandHandler`",
                    "- Services: `ICestasRepository`",
                    "",
                    "Fluxo:",
                    "- Recebe `CadastrarCestaCommand` com nome/descrição e lista de ativos.",
                    "- Valida entrada (FluentValidation via pipeline MediatR).",
                    "- Verifica existência de cesta ativa e cria/persiste.",
                    "- Retorna `201 Created` com `CadastrarCestaResponseDto`.",
                    "",
                    "Regras de negócio:",
                    "- (RN-014) Deve conter exatamente 5 ativos.",
                    "- (RN-015) Soma dos percentuais deve ser exatamente 100%.",
                    "- (RN-016) Percentual por ativo deve ser > 0.",
                    "",
                    "Validações:",
                    "- Nome obrigatório; descrição até 500 chars.",
                    "- Ticker obrigatório; ordem entre 1 e 5; tickers não duplicados.",
                    "",
                    "Efeitos colaterais:",
                    "- Persistência: criação de cesta e seus ativos.",
                    "",
                    "Edge cases:",
                    "- Já existe cesta ativa → `400` com `{ errors: [...] }`.",
                    "- Violação de RN-014/RN-015/RN-016 no validator → `500` com corpo vazio (estado atual do Host)."
                );

                AddJsonRequestExample(operation, new OpenApiObject
                {
                    ["nome"] = new OpenApiString("Cesta Balanceada 60/40"),
                    ["descricao"] = new OpenApiString("Cesta com 5 ativos, percentuais somando 100%."),
                    ["ativos"] = new OpenApiArray
                    {
                        new OpenApiObject { ["ticker"] = new OpenApiString("ITUB4"), ["percentual"] = new OpenApiDouble(30), ["ordem"] = new OpenApiInteger(1) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("VALE3"), ["percentual"] = new OpenApiDouble(25), ["ordem"] = new OpenApiInteger(2) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("PETR4"), ["percentual"] = new OpenApiDouble(20), ["ordem"] = new OpenApiInteger(3) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("BBDC4"), ["percentual"] = new OpenApiDouble(15), ["ordem"] = new OpenApiInteger(4) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("ABEV3"), ["percentual"] = new OpenApiDouble(10), ["ordem"] = new OpenApiInteger(5) }
                    }
                });

                AddJsonResponseExample(operation, "201", new OpenApiObject
                {
                    ["cestaId"] = new OpenApiLong(10),
                    ["nome"] = new OpenApiString("Cesta Balanceada 60/40"),
                    ["status"] = new OpenApiString("ATIVA"),
                    ["dataCriacao"] = new OpenApiString(DateTime.UtcNow.ToString("O")),
                    ["ativos"] = new OpenApiArray
                    {
                        new OpenApiObject { ["ticker"] = new OpenApiString("ITUB4"), ["percentual"] = new OpenApiDouble(30), ["ordem"] = new OpenApiInteger(1) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("VALE3"), ["percentual"] = new OpenApiDouble(25), ["ordem"] = new OpenApiInteger(2) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("PETR4"), ["percentual"] = new OpenApiDouble(20), ["ordem"] = new OpenApiInteger(3) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("BBDC4"), ["percentual"] = new OpenApiDouble(15), ["ordem"] = new OpenApiInteger(4) },
                        new OpenApiObject { ["ticker"] = new OpenApiString("ABEV3"), ["percentual"] = new OpenApiDouble(10), ["ordem"] = new OpenApiInteger(5) }
                    }
                });

                AddJsonResponseExample(operation, "400", new OpenApiObject
                {
                    ["errors"] = new OpenApiArray
                    {
                        new OpenApiString("Já existe uma cesta ativa cadastrada."),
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

