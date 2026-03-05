using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Configurations;

public class HistoricoAporteConfiguration : IEntityTypeConfiguration<HistoricoAporte>
{
    public void Configure(EntityTypeBuilder<HistoricoAporte> builder)
    {
        builder.ToTable("clientes_historico_aportes");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).ValueGeneratedOnAdd();

        builder.Property(h => h.ClienteId)
            .HasColumnName("cliente_id")
            .IsRequired();

        builder.Property(h => h.ValorAnterior)
            .HasColumnName("valor_anterior")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(h => h.ValorNovo)
            .HasColumnName("valor_novo")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(h => h.DataAlteracao)
            .HasColumnName("data_alteracao")
            .IsRequired();

        builder.Property(h => h.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(h => h.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Índices
        builder.HasIndex(h => h.ClienteId).HasDatabaseName("ix_historico_aportes_cliente_id");
    }
}
