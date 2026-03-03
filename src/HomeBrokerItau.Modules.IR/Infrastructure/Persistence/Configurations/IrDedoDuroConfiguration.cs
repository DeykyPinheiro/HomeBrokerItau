using HomeBrokerItau.Modules.IR.Domain.Entities;
using HomeBrokerItau.Modules.IR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.IR.Infrastructure.Persistence.Configurations;

public class IrDedoDuroConfiguration : IEntityTypeConfiguration<IrDedoDuro>
{
    public void Configure(EntityTypeBuilder<IrDedoDuro> builder)
    {
        builder.ToTable("ir_dedo_duro");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.DistribuicaoCompraId).HasColumnName("distribuicao_compra_id").IsRequired();
        builder.Property(i => i.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(i => i.ValorBase).HasColumnName("valor_base").HasPrecision(18, 6).IsRequired();
        builder.Property(i => i.Aliquota).HasPrecision(5, 4).IsRequired();
        builder.Property(i => i.ValorIr).HasColumnName("valor_ir").HasPrecision(18, 6).IsRequired();
        builder.Property(i => i.DataPublicacaoKafka).HasColumnName("data_publicacao_kafka");
        builder.Property(i => i.StatusPublicacao).HasColumnName("status_publicacao").HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(i => i.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(i => i.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(i => i.DistribuicaoCompraId).IsUnique().HasDatabaseName("ix_ir_dedo_duro_distribuicao");
        builder.HasIndex(i => i.StatusPublicacao).HasDatabaseName("ix_ir_dedo_duro_status");
        builder.HasIndex(i => new { i.StatusPublicacao, i.CreatedAt }).HasDatabaseName("ix_ir_dedo_duro_status_created");
    }
}
