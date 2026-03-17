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

        return app;
    }
}