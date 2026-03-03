using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Custodia.Infrastructure.Persistence.Configurations;

public class CustodiaMasterConfiguration : IEntityTypeConfiguration<CustodiaMaster>
{
    public void Configure(EntityTypeBuilder<CustodiaMaster> builder)
    {
        builder.ToTable("custodia_master");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(c => c.SaldoDisponivel).HasColumnName("saldo_disponivel").HasPrecision(18, 6).IsRequired();
        builder.Property(c => c.DataUltimaAtualizacao).HasColumnName("data_ultima_atualizacao").IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(c => c.ClienteId).IsUnique().HasDatabaseName("ix_custodia_master_cliente");

        builder.HasMany(c => c.Ativos)
            .WithOne(a => a.CustodiaMaster)
            .HasForeignKey(a => a.CustodiaMasterId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
