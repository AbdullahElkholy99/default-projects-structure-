namespace MedRepTracking.Infrastructure.Data.Configurations.Users;

using MedRepTracking.Entities.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);

        // Identity-provided properties are handled by IdentityDbContext.

        // Custom properties
        builder.Property(user => user.FirstName).HasMaxLength(100);
        builder.Property(user => user.LastName).HasMaxLength(100);
        builder.Property(user => user.ProfileImageUrl).HasMaxLength(500);
        builder.Property(user => user.TwoFactorSecret).HasMaxLength(128);

        // Unique indexes for identity properties (UserName, Email)
        builder.HasIndex(user => user.UserName).IsUnique();
        builder.HasIndex(user => user.NormalizedUserName).IsUnique();
        builder.HasIndex(user => user.Email).IsUnique();
        builder.HasIndex(user => user.NormalizedEmail).IsUnique();

        builder.HasMany(user => user.RefreshTokens)
            .WithOne(token => token.User)
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(user => user.ExternalLogins)
            .WithOne(login => login.User)
            .HasForeignKey(login => login.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(user => user.UserPermissions)
            .WithOne(permission => permission.User)
            .HasForeignKey(permission => permission.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Apply soft-delete query filter (handled at the entity level too,
        // but also at the config level for EF)
        builder.HasQueryFilter(user => !user.IsDeleted);
    }
}
