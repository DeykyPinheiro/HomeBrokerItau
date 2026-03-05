using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Enums;
using HomeBrokerItau.Shared.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("clientes_clientes");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        // Value Converters para Value Objects
        builder.Property(c => c.Cpf)
            .HasConversion(
                v => v.Valor,
                v => new CPF(v))
            .HasColumnName("cpf")
            .HasMaxLength(11)
            .IsRequired();

        builder.Property(c => c.Nome).HasMaxLength(100).IsRequired();

        builder.Property(c => c.Email)
            .HasConversion(
                v => v.Endereco,
                v => new Email(v))
            .HasColumnName("email")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.ValorAporteMensal)
            .HasColumnName("valor_aporte_mensal")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.DataAdesao)
            .HasColumnName("data_adesao")
            .IsRequired();

        builder.Property(c => c.DataCancelamento)
            .HasColumnName("data_cancelamento");

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Relacionamentos
        builder.HasOne(c => c.ContaGrafica)
            .WithOne(cg => cg.Cliente)
            .HasForeignKey<ContaGrafica>(cg => cg.ClienteId);

        builder.HasOne(c => c.CustodiaFilhote)
            .WithOne(cf => cf.Cliente)
            .HasForeignKey<CustodiaFilhote>(cf => cf.ClienteId);

        builder.HasMany(c => c.HistoricoAportes)
            .WithOne(h => h.Cliente)
            .HasForeignKey(h => h.ClienteId);

        // Índices
        builder.HasIndex(c => c.Cpf).IsUnique().HasDatabaseName("ix_clientes_cpf");
        builder.HasIndex(c => c.Status).HasDatabaseName("ix_clientes_status");
    }
}
