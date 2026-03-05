using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Configurations;

public class ContaGraficaConfiguration : IEntityTypeConfiguration<ContaGrafica>
{
    public void Configure(EntityTypeBuilder<ContaGrafica> builder)
    {
        builder.ToTable("clientes_contas_graficas");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.ClienteId)
            .HasColumnName("cliente_id")
            .IsRequired();

        builder.Property(c => c.NumeroConta)
            .HasColumnName("numero_conta")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(c => c.Digito)
            .HasColumnName("digito")
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(c => c.DataAbertura)
            .HasColumnName("data_abertura")
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Índices
        builder.HasIndex(c => c.ClienteId).IsUnique().HasDatabaseName("ix_contas_graficas_cliente_id");
        builder.HasIndex(c => c.NumeroConta).IsUnique().HasDatabaseName("ix_contas_graficas_numero_conta");
    }
}
