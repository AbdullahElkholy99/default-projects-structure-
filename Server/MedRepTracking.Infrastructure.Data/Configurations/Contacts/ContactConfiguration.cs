namespace MedRepTracking.Infrastructure.Data.Configurations.Contacts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MedRepTracking.Entities.Models.Contacts;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("Contacts");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(c => c.NameAr)
            .HasMaxLength(80);

        builder.Property(c => c.Account)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Grade)
            .HasMaxLength(1)
            .IsRequired();

        builder.Property(c => c.Shift)
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(c => c.Phone)
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(c => c.Address)
            .HasMaxLength(150);

        // Saved clinic location (shared by all reps, set by first visit recorder)
        builder.Property(c => c.Latitude)
            .HasColumnType("decimal(9,6)");

        builder.Property(c => c.Longitude)
            .HasColumnType("decimal(9,6)");

        builder.Property(c => c.LocationSavedAt);

        builder.Property(c => c.LocationSavedByMedRepId);

        builder.Property(c => c.LocationSourceVisitId);

        builder.Property(c => c.CreatedBy)
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        // Unique index on normalized phone
        builder.HasIndex(c => c.Phone)
            .IsUnique();

        // Unique on (lower-cased name, lower-cased account)
        builder.HasIndex(c => EF.Functions.Lower(c.Name), EF.Functions.Lower(c.Account))
            .IsUnique();

        // Soft delete filter
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}