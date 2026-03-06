using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Cestas.Infrastructure.Persistence.Configurations;

public class CestaConfiguration : IEntityTypeConfiguration<Cesta>
{
    public void Configure(EntityTypeBuilder<Cesta> builder)
    {
        builder.ToTable("cestas_cestas");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.Nome).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Descricao).HasMaxLength(500);
        builder.Property(c => c.DataCriacao).HasColumnName("data_criacao").IsRequired();
        builder.Property(c => c.DataDesativacao).HasColumnName("data_desativacao");
        builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at").IsRequired();

        // RN-018: Apenas uma cesta pode estar ativa por vez
        builder.HasIndex(c => c.Status)
            .HasDatabaseName("ix_cestas_status")
            .IsUnique()
            .HasFilter("status = 'Ativa'");

        builder.HasMany(c => c.Ativos)
            .WithOne(a => a.Cesta)
            .HasForeignKey(a => a.CestaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}