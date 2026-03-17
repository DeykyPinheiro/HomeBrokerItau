using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;
using HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Outbox;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Configurations;
using HomeBrokerItau.Modules.Compras.Domain.Entities;
using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using HomeBrokerItau.Modules.IR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Infrastructure.Persistence;

public class HomeBrokerDbContext : DbContext
{
    public DbSet<Cliente> Clientes { get; set; } = null!;
    public DbSet<Cesta> Cestas { get; set; } = null!;
    public DbSet<AtivoCesta> AtivosCesta { get; set; } = null!;
    public DbSet<CustodiaMaster> CustodiasMaster { get; set; } = null!;
    public DbSet<HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaFilhote> CustodiasFilhote { get; set; } = null!;
    public DbSet<OrdemCompra> OrdensCompra { get; set; } = null!;
    public DbSet<DistribuicaoCompra> DistribuicoesCompra { get; set; } = null!;
    public DbSet<IrDedoDuro> IrDedoDuro { get; set; } = null!;
    public DbSet<Cotacao> Cotacoes { get; set; } = null!;
    public DbSet<CompraProgramada> ComprasProgramadas { get; set; } = null!;

    public HomeBrokerDbContext(DbContextOptions<HomeBrokerDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ignorar Value Objects - eles serão mapeados via Value Converters
        modelBuilder.Ignore<CPF>();
        modelBuilder.Ignore<Email>();
        // DomainEvent não é entidade persistida; apenas transportada em memória
        modelBuilder.Ignore<DomainEvent>();

        // Outbox (BuildingBlocks)
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());

        // Aplicar configurações de cada módulo (assemblies separados)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClienteConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HomeBrokerItau.Modules.Cestas.Infrastructure.Persistence.Configurations.CestaConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HomeBrokerItau.Modules.Custodia.Infrastructure.Persistence.Configurations.CustodiaMasterConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Configurations.OrdemCompraConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Configurations.CompraProgramadaConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HomeBrokerItau.Modules.IR.Infrastructure.Persistence.Configurations.IrDedoDuroConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HomeBrokerItau.Modules.Cotacoes.Infrastructure.Persistence.Configurations.CotacaoConfiguration).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}