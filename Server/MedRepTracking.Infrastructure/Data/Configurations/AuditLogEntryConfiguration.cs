namespace MedRepTracking.Infrastructure.Data.Configurations;

using MedRepTracking.Entities.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.ToTable("AuditLogEntries");
        builder.HasKey(entry => entry.Id);

        builder.Property(entry => entry.Action).IsRequired().HasMaxLength(100);
        builder.Property(entry => entry.Resource).HasMaxLength(100);
        builder.Property(entry => entry.Details).HasMaxLength(1000);
        builder.Property(entry => entry.IpAddress).HasMaxLength(64);

        builder.HasIndex(entry => entry.OccurredAtUtc);
        builder.HasIndex(entry => entry.TargetUserId);
        builder.HasIndex(entry => entry.Action);
    }
}