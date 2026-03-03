using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Custodia.Infrastructure.Persistence.Configurations;

public class CustodiaFilhoteConfiguration : IEntityTypeConfiguration<CustodiaFilhote>
{
    public void Configure(EntityTypeBuilder<CustodiaFilhote> builder)
    {
        builder.ToTable("custodia_filhotes");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.CustodiaMasterId).HasColumnName("custodia_master_id").IsRequired();
        builder.Property(c => c.Ticker).HasMaxLength(10).IsRequired();
        builder.Property(c => c.Quantidade).HasPrecision(18, 6).IsRequired();
        builder.Property(c => c.PrecoMedio).HasColumnName("preco_medio").HasPrecision(18, 6).IsRequired();
        builder.Property(c => c.DataUltimaCompra).HasColumnName("data_ultima_compra").IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(c => new { c.CustodiaMasterId, c.Ticker }).IsUnique().HasDatabaseName("ix_custodia_filhotes_master_ticker");
    }
}
