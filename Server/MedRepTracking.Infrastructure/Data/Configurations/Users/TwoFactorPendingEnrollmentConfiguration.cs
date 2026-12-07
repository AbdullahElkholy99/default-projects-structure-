namespace MedRepTracking.Infrastructure.Data.Configurations.Users;

using MedRepTracking.Entities.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class TwoFactorPendingEnrollmentConfiguration : IEntityTypeConfiguration<TwoFactorPendingEnrollment>
{
    public void Configure(EntityTypeBuilder<TwoFactorPendingEnrollment> builder)
    {
        builder.ToTable("TwoFactorPendingEnrollments");
        builder.HasKey(enrollment => enrollment.Id);

        builder.Property(enrollment => enrollment.ProtectedSecret)
            .IsRequired()
            .HasMaxLength(2048);

        // One enrollment at a time per user. Replacement deletes the previous row before the
        // new row is added, so an abandoned or superseded challenge cannot be confirmed later.
        builder.HasIndex(enrollment => enrollment.UserId).IsUnique();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(enrollment => enrollment.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
