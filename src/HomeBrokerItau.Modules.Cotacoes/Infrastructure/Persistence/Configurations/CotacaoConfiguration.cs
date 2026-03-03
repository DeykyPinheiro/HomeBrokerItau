using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.Cotacoes.Infrastructure.Persistence.Configurations;

public class CotacaoConfiguration : IEntityTypeConfiguration<Cotacao>
{
    public void Configure(EntityTypeBuilder<Cotacao> builder)
    {
        builder.ToTable("cotacoes_cotacoes");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.DataPregao)
            .HasColumnName("data_pregao")
            .HasColumnType("DATE")
            .IsRequired();

        builder.Property(c => c.Ticker)
            .HasColumnName("ticker")
            .HasMaxLength(12)
            .IsRequired();

        builder.Property(c => c.TipoMercado)
            .HasColumnName("tipo_mercado")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.CodigoBdi)
            .HasColumnName("codigo_bdi")
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(c => c.NomeEmpresa)
            .HasColumnName("nome_empresa")
            .HasMaxLength(12)
            .IsRequired();

        builder.Property(c => c.PrecoAbertura)
            .HasColumnName("preco_abertura")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(c => c.PrecoMaximo)
            .HasColumnName("preco_maximo")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(c => c.PrecoMinimo)
            .HasColumnName("preco_minimo")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(c => c.PrecoMedio)
            .HasColumnName("preco_medio")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(c => c.PrecoFechamento)
            .HasColumnName("preco_fechamento")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(c => c.QuantidadeNegociada)
            .HasColumnName("quantidade_negociada")
            .IsRequired();

        builder.Property(c => c.VolumeNegociado)
            .HasColumnName("volume_negociado")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(c => c.NumeroNegocios)
            .HasColumnName("numero_negocios")
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Índices
        builder.HasIndex(c => c.DataPregao)
            .HasDatabaseName("IX_cotacoes_data_pregao");

        builder.HasIndex(c => new { c.Ticker, c.DataPregao })
            .IsUnique()
            .HasDatabaseName("IX_cotacoes_ticker_data");

        builder.HasIndex(c => c.PrecoFechamento)
            .HasDatabaseName("IX_cotacoes_preco_fechamento");
    }
}
