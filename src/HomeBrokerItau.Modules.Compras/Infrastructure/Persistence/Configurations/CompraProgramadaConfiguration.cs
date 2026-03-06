using HomeBrokerItau.Modules.Compras.Domain.Entities;
using HomeBrokerItau.Modules.Compras.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Configurations;

public class CompraProgramadaConfiguration : IEntityTypeConfiguration<CompraProgramada>
{
    public void Configure(EntityTypeBuilder<CompraProgramada> builder)
    {
        builder.ToTable("compras_programadas");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(c => c.CestaId).HasColumnName("cesta_id").IsRequired();
        builder.Property(c => c.ValorAporte).HasColumnName("valor_aporte").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.DataProgramada).HasColumnName("data_programada").IsRequired();
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(c => c.DataExecucao).HasColumnName("data_execucao");
        builder.Property(c => c.CorrelationId).HasColumnName("correlation_id").HasMaxLength(100);
        builder.Property(c => c.Erro).HasColumnName("erro").HasMaxLength(500);
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(c => c.ClienteId).HasDatabaseName("ix_compras_programadas_cliente_id");
        builder.HasIndex(c => c.DataProgramada).HasDatabaseName("ix_compras_programadas_data");
        builder.HasIndex(c => c.Status).HasDatabaseName("ix_compras_programadas_status");
        builder.HasIndex(c => new { c.DataExecucao, c.Status }).HasDatabaseName("ix_compras_programadas_execucao_status");
    }
}
