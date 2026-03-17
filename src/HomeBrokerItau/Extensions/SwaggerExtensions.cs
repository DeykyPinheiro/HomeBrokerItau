using HomeBrokerItau.Modules.Cestas.API.Documentation;
using HomeBrokerItau.Modules.Clientes.API.Documentation;
using HomeBrokerItau.Modules.Compras.API.Documentation;
using HomeBrokerItau.Modules.Cotacoes.API.Documentation;
using HomeBrokerItau.Modules.Rebalanceamento.API.Documentation;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace HomeBrokerItau.Extensions;

/// <summary>
/// Extensões para configuração do Swagger.
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Configura o Swagger com documentação detalhada e XML comments.
    /// </summary>
    public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            // Evita conflito de schemaId quando existem tipos com o mesmo nome em namespaces diferentes
            // (ex.: AtivoCestaInput em commands distintos).
            options.CustomSchemaIds(type => type.FullName);

            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "HomeBrokerItau API",
                Version = "v1",
                Description = "API para sistema de compra programada de ações - HomeBroker Itaú Corretora.",
                Contact = new OpenApiContact
                {
                    Name = "Itaú Corretora",
                    Email = "suporte@itaucorretora.com.br"
                },
                License = new OpenApiLicense
                {
                    Name = "MIT",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                }
            });

            // Incluir XML comments
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // Agrupamento por módulo (derivado do namespace do controller)
            options.TagActionsBy(api =>
            {
                var ns = api.ActionDescriptor?.EndpointMetadata?
                    .OfType<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>()
                    .FirstOrDefault()?.ControllerTypeInfo?.Namespace;

                // Fallback mais confiável: ActionDescriptor já é ControllerActionDescriptor nos controllers.
                if (api.ActionDescriptor is Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor cad)
                    ns = cad.ControllerTypeInfo.Namespace;

                if (string.IsNullOrWhiteSpace(ns))
                    return new[] { "Host" };

                const string marker = "HomeBrokerItau.Modules.";
                var idx = ns.IndexOf(marker, StringComparison.Ordinal);
                if (idx < 0)
                    return new[] { "Host" };

                var rest = ns[(idx + marker.Length)..]; // Ex: "Clientes.API.Controllers"
                var moduleName = rest.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault();

                return new[] { string.IsNullOrWhiteSpace(moduleName) ? "Host" : moduleName };
            });

            // Documentação "Stripe-like" baseada no comportamento REAL (OperationFilters por módulo)
            ClientesDocumentation.Configure(options);
            CestasDocumentation.Configure(options);
            ComprasDocumentation.Configure(options);
            CotacoesDocumentation.Configure(options);
            RebalanceamentoDocumentation.Configure(options);
        });

        return services;
    }

    /// <summary>
    /// Configura o middleware do Swagger UI.
    /// </summary>
    public static IApplicationBuilder UseCustomSwagger(this IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseSwagger(c =>
        {
            c.RouteTemplate = "swagger/{documentName}/swagger.json";
        });

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("./v1/swagger.json", "HomeBrokerItau API v1");
            options.DocumentTitle = "HomeBrokerItau API Documentation";
            options.DefaultModelsExpandDepth(1);
            options.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Example);
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
            options.DisplayRequestDuration();
            options.EnableTryItOutByDefault();
            options.RoutePrefix = "swagger";
        });

        // Redoc público consumindo o MESMO swagger.json
        app.UseReDoc(options =>
        {
            options.RoutePrefix = "docs";
            options.SpecUrl = "/swagger/v1/swagger.json";
            options.DocumentTitle = "HomeBrokerItau API Docs";
            options.HideDownloadButton();
            options.ExpandResponses("200,201,204");
            options.RequiredPropsFirst();
            options.NoAutoAuth();
        });

        return app;
    }
}