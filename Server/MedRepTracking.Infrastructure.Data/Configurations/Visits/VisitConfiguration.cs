namespace MedRepTracking.Infrastructure.Data.Configurations.Visits;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MedRepTracking.Entities.Models.Visits;

public class VisitConfiguration : IEntityTypeConfiguration<Visit>
{
    public void Configure(EntityTypeBuilder<Visit> builder)
    {
        builder.ToTable("Visits");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.VisitType)
            .IsRequired();

        builder.Property(v => v.VisitDate)
            .IsRequired();

        builder.Property(v => v.DayPeriod)
            .IsRequired();

        builder.Property(v => v.CallType)
            .IsRequired();

        builder.Property(v => v.DoubleMedRepId)
            .IsRequired(false);

        builder.Property(v => v.NextCallDate)
            .IsRequired(false);

        builder.Property(v => v.NextCallTime)
            .HasMaxLength(10)
            .IsRequired(false);

        builder.Property(v => v.Comment)
            .HasMaxLength(500);

        builder.Property(v => v.Latitude)
            .IsRequired();

        builder.Property(v => v.Longitude)
            .IsRequired();

        builder.Property(v => v.LocationAccuracyMeters)
            .IsRequired();

        builder.Property(v => v.DistanceFromSavedLocationMeters)
            .IsRequired(false);

        builder.Property(v => v.IsFirstLocationCapture)
            .IsRequired();

        builder.Property(v => v.CreatedBy)
            .IsRequired();

        builder.Property(v => v.CreatedAt)
            .IsRequired();

        // Foreign keys
        builder.HasOne(v => v.MedRep)
            .WithMany()
            .HasForeignKey(v => v.MedRepId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Contact)
            .WithMany()
            .HasForeignKey(v => v.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(v => new { v.MedRepId, v.VisitDate });
        builder.HasIndex(v => new { v.ContactId, v.VisitDate });

        // Unique: (VisitId, ProductId) is enforced via VisitProduct configuration
        // Unique: (VisitId, GiftId) is enforced via VisitGift configuration
    }
}