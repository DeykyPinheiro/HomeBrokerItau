using HomeBrokerItau.Modules.Compras.Domain.Entities;
using HomeBrokerItau.Modules.Compras.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Configurations;

public class OrdemCompraConfiguration : IEntityTypeConfiguration<OrdemCompra>
{
    public void Configure(EntityTypeBuilder<OrdemCompra> builder)
    {
        builder.ToTable("compras_ordens");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedOnAdd();

        builder.Property(o => o.DataExecucao).HasColumnName("data_execucao").IsRequired();
        builder.Property(o => o.ValorTotalAporte).HasColumnName("valor_total_aporte").HasPrecision(18, 2).IsRequired();
        builder.Property(o => o.QuantidadeClientes).HasColumnName("quantidade_clientes").IsRequired();
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(o => o.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(o => o.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(o => o.Status).HasDatabaseName("ix_compras_ordens_status");
        builder.HasIndex(o => o.DataExecucao).HasDatabaseName("ix_compras_ordens_data");

        builder.HasMany(o => o.Distribuicoes)
            .WithOne(d => d.OrdemCompra)
            .HasForeignKey(d => d.OrdemCompraId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
