using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Configurations;

public class CustodiaFilhoteConfiguration : IEntityTypeConfiguration<CustodiaFilhote>
{
    public void Configure(EntityTypeBuilder<CustodiaFilhote> builder)
    {
        builder.ToTable("clientes_custodias_filhotes");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.ClienteId)
            .HasColumnName("cliente_id")
            .IsRequired();

        builder.Property(c => c.ContaGraficaId)
            .HasColumnName("conta_grafica_id")
            .IsRequired();

        builder.Property(c => c.Saldo)
            .HasColumnName("saldo")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Relacionamentos
        builder.HasOne(c => c.ContaGrafica)
            .WithOne()
            .HasForeignKey<CustodiaFilhote>(c => c.ContaGraficaId);

        // Índices
        builder.HasIndex(c => c.ClienteId).IsUnique().HasDatabaseName("ix_custodias_filhotes_cliente_id");
        builder.HasIndex(c => c.ContaGraficaId).HasDatabaseName("ix_custodias_filhotes_conta_grafica_id");
    }
}
