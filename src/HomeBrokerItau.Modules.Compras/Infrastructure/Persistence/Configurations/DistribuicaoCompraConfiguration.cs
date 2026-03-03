using HomeBrokerItau.Modules.Compras.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Configurations;

public class DistribuicaoCompraConfiguration : IEntityTypeConfiguration<DistribuicaoCompra>
{
    public void Configure(EntityTypeBuilder<DistribuicaoCompra> builder)
    {
        builder.ToTable("compras_distribuicoes");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

        builder.Property(d => d.OrdemCompraId).HasColumnName("ordem_compra_id").IsRequired();
        builder.Property(d => d.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(d => d.Ticker).HasMaxLength(10).IsRequired();
        builder.Property(d => d.Quantidade).HasPrecision(18, 6).IsRequired();
        builder.Property(d => d.PrecoUnitario).HasColumnName("preco_unitario").HasPrecision(18, 6).IsRequired();
        builder.Property(d => d.ValorTotal).HasColumnName("valor_total").HasPrecision(18, 6).IsRequired();
        builder.Property(d => d.IrDedoDuro).HasColumnName("ir_dedo_duro").HasPrecision(18, 6).IsRequired();
        builder.Property(d => d.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(d => d.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(d => new { d.OrdemCompraId, d.ClienteId }).HasDatabaseName("ix_compras_distribuicoes_ordem_cliente");
        builder.HasIndex(d => d.Ticker).HasDatabaseName("ix_compras_distribuicoes_ticker");
    }
}
