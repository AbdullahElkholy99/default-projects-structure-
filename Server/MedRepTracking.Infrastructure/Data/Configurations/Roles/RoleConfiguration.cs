namespace MedRepTracking.Infrastructure.Data.Configurations.Roles;

using MedRepTracking.Entities.Models.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class RoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(role => role.Id);

        builder.Property(role => role.Name).IsRequired().HasMaxLength(100);
        builder.Property(role => role.Description).HasMaxLength(500);

        builder.HasIndex(role => role.Name).IsUnique();

        // Identity handles the role-permission claims via IdentityRoleClaim<Guid>
        // (AspNetRoleClaims table)
    }
}
