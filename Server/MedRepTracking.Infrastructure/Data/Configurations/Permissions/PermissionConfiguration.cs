namespace MedRepTracking.Infrastructure.Data.Configurations.Permissions;

using MedRepTracking.Entities.Models.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions");
        builder.HasKey(permission => permission.Id);

        builder.Property(permission => permission.Name).IsRequired().HasMaxLength(100);
        builder.Property(permission => permission.Group).HasMaxLength(50);
        builder.Property(permission => permission.Description).HasMaxLength(200);

        builder.HasIndex(permission => permission.Name).IsUnique();
    }
}