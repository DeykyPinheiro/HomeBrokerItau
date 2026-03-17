using HomeBrokerItau.Modules.BuildingBlocks.Infrastructure;
using HomeBrokerItau.Modules.Cestas.Infrastructure;
using HomeBrokerItau.Modules.Clientes.Infrastructure;
using HomeBrokerItau.Modules.Compras;
using HomeBrokerItau.Modules.Cotacoes;
using HomeBrokerItau.Modules.Custodia;
using HomeBrokerItau.Modules.Distribuicao;
using HomeBrokerItau.Extensions;
using HomeBrokerItau.Modules.IR;
using HomeBrokerItau.Modules.Rebalanceamento;
using HomeBrokerItau.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Formatting.Json;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new JsonFormatter())
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configurar Serilog
    builder.Host.AddCustomSerilog();

    // Configurar OpenTelemetry
    builder.Services.AddCustomOpenTelemetry(builder.Configuration);

    // Configurar Health Checks
    builder.Services.AddCustomHealthChecks(builder.Configuration);

    // Configurar Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddCustomSwagger();

    // Configurar Controllers (padrão PocMonolitoModularSeparacaoFisica)
    builder.Services.AddControllers()
        .ConfigureApplicationPartManager(manager =>
        {
            manager.ApplicationParts.Add(new Microsoft.AspNetCore.Mvc.ApplicationParts.AssemblyPart(typeof(HomeBrokerItau.Modules.Clientes.API.Controllers.ClientesController).Assembly));
            manager.ApplicationParts.Add(new Microsoft.AspNetCore.Mvc.ApplicationParts.AssemblyPart(typeof(HomeBrokerItau.Modules.Cestas.API.Controllers.CestasController).Assembly));
        });

    // Configurar Building Blocks Infrastructure
    builder.Services.AddBuildingBlocksInfrastructure(options =>
        options.UseMySql(
            builder.Configuration.GetConnectionString("Default"),
            new MySqlServerVersion(new Version(8, 0, 40))));

    // Configurar DbContext
    builder.Services.AddDbContext<HomeBrokerDbContext>(options =>
        options.UseMySql(
            builder.Configuration.GetConnectionString("Default"),
            new MySqlServerVersion(new Version(8, 0, 40)),
            mysqlOptions => mysqlOptions.MigrationsAssembly("HomeBrokerItau")));

    builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<HomeBrokerDbContext>());

    var migrateOnly = args.Contains("--migrate-only");

    if (!migrateOnly)
    {
        builder.Services
            .AddClientesModule(builder.Configuration.GetConnectionString("Default")!)
            .AddCestasModule()
            .AddCustodiaModule()
            .AddComprasModule(builder.Configuration, builder.Configuration.GetConnectionString("Default")!)
            .AddCotacoesModule()
            .AddRebalanceamentoModule();
    }

    var app = builder.Build();

    if (migrateOnly)
    {
        Log.Information("Executando migrations...");
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HomeBrokerDbContext>();
        await db.Database.MigrateAsync();
        Log.Information("Migrations concluídas.");
        return;
    }

    // Configurar Swagger
    app.UseCustomSwagger(app.Environment);

    // Health Checks endpoints
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        Predicate = _ => true,
        ResponseWriter = HealthCheckResponseWriter.WriteResponse
    });

    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("infra"),
        ResponseWriter = HealthCheckResponseWriter.WriteResponse
    });

    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("self"),
        ResponseWriter = HealthCheckResponseWriter.WriteResponse
    });

    app.MapGet("/", () => Results.Redirect("/swagger"));

    // Mapear Controllers (padrão PocMonolitoModularSeparacaoFisica)
    app.MapControllers();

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

public partial class Program { }
