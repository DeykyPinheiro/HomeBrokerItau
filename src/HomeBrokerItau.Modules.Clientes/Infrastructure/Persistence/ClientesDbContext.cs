using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence;

public class ClientesDbContext : DbContext
{
    public ClientesDbContext(DbContextOptions<ClientesDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; } = null!;
    public DbSet<ContaGrafica> ContasGraficas { get; set; } = null!;
    public DbSet<CustodiaFilhote> CustodiasFilhotes { get; set; } = null!;
    public DbSet<HistoricoAporte> HistoricoAportes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new ContaGraficaConfiguration());
        modelBuilder.ApplyConfiguration(new CustodiaFilhoteConfiguration());
        modelBuilder.ApplyConfiguration(new HistoricoAporteConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
