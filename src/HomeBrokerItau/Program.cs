using HomeBrokerItau.Cestas;
using HomeBrokerItau.Clientes;
using HomeBrokerItau.Compras;
using HomeBrokerItau.Custodia;
using HomeBrokerItau.Distribuicao;
using HomeBrokerItau.IR;
using HomeBrokerItau.Rebalanceamento;
using HomeBrokerItau.Shared;
using Serilog;
using Serilog.Formatting.Json;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new JsonFormatter())
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .WriteTo.Console(new JsonFormatter()));

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "HomeBrokerItau API",
            Version = "v1"
        });
    });

    builder.Services
        .AddSharedModule()
        .AddClientesModule()
        .AddCestasModule()
        .AddComprasModule()
        .AddDistribuicaoModule()
        .AddRebalanceamentoModule()
        .AddCustodiaModule()
        .AddIRModule();

    builder.Services
        .AddHealthChecks();

    var app = builder.Build();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "HomeBrokerItau API v1");
    });

    app.MapHealthChecks("/health");

    app.MapGet("/", () => Results.Ok(new { status = "ok", version = "1.0" }));

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Aplicação encerrada inesperadamente.");
}
finally
{
    Log.CloseAndFlush();
}
