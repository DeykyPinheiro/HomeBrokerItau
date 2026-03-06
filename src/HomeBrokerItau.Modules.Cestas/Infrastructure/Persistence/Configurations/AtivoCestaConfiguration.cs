using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Cestas.Infrastructure.Persistence.Configurations;

public class AtivoCestaConfiguration : IEntityTypeConfiguration<AtivoCesta>
{
    public void Configure(EntityTypeBuilder<AtivoCesta> builder)
    {
        builder.ToTable("cestas_ativos");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedOnAdd();

        builder.Property(a => a.CestaId).HasColumnName("cesta_id").IsRequired();
        builder.Property(a => a.Ticker).HasMaxLength(10).IsRequired();
        builder.Property(a => a.PercentualAlocacao).HasColumnName("percentual_alocacao").HasPrecision(5, 2).IsRequired();
        builder.Property(a => a.Ordem).IsRequired();
        builder.Property(a => a.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(a => a.UpdatedAt).HasColumnName("updated_at").IsRequired();

        // Índice único para cesta_id + ticker
        builder.HasIndex(a => new { a.CestaId, a.Ticker })
            .IsUnique()
            .HasDatabaseName("ix_cestas_ativos_cesta_ticker");

        // Índice único para cesta_id + ordem
        builder.HasIndex(a => new { a.CestaId, a.Ordem })
            .IsUnique()
            .HasDatabaseName("ix_cestas_ativos_cesta_ordem");
    }
}