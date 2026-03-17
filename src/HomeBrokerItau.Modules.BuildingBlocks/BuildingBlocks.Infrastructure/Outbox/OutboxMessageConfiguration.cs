using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeBrokerItau.Modules.BuildingBlocks.Infrastructure.Outbox;

/// <summary>
/// EF Core configuration for the OutboxMessage entity.
/// </summary>
public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages", "outbox");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.EventType)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(m => m.Payload)
            .IsRequired();

        builder.Property(m => m.OccurredOn)
            .IsRequired();

        builder.Property(m => m.ProcessedOn);

        builder.Property(m => m.Error);

        builder.Property(m => m.RetryCount)
            .HasDefaultValue(0);

        builder.HasIndex(m => new { m.ProcessedOn, m.RetryCount })
            .HasDatabaseName("IX_OutboxMessages_Unprocessed");
    }
}
