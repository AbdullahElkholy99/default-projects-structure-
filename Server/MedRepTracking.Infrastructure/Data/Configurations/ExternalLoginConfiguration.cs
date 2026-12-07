namespace MedRepTracking.Infrastructure.Data.Configurations;

using MedRepTracking.Entities.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class ExternalLoginConfiguration : IEntityTypeConfiguration<ExternalLogin>
{
    public void Configure(EntityTypeBuilder<ExternalLogin> builder)
    {
        builder.ToTable("ExternalLogins");
        builder.HasKey(login => login.Id);

        builder.Property(login => login.Provider).IsRequired().HasMaxLength(50);
        builder.Property(login => login.ProviderKey).IsRequired().HasMaxLength(256);

        builder.HasIndex(login => new { login.Provider, login.ProviderKey }).IsUnique();
        builder.HasIndex(login => login.UserId);

        builder.HasOne(login => login.User)
            .WithMany(user => user.ExternalLogins)
            .HasForeignKey(login => login.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
