namespace MedRepTracking.Infrastructure.Data;

using MedRepTracking.Entities.Audit;
using MedRepTracking.Entities.Models.Permissions;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<AuditLogEntry> AuditLogEntries => Set<AuditLogEntry>();

    // Custom RefreshToken entity (stored alongside Identity tables)
    public DbSet<UserRefreshToken> RefreshTokens => Set<UserRefreshToken>();

    // Server-held, expiring MFA enrollment secrets (AUTH-05)
    public DbSet<TwoFactorPendingEnrollment> TwoFactorPendingEnrollments => Set<TwoFactorPendingEnrollment>();

    // Permission catalog (static permission names source)
    public DbSet<Permission> Permissions => Set<Permission>();

    // Direct user permission overrides (grant / deny)
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply remaining generic entity configurations from the project
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Configure ApplicationUser: table name and soft-delete filter
        modelBuilder.Entity<ApplicationUser>(builder =>
        {
            builder.ToTable("Users");
            builder.HasQueryFilter(u => !u.IsDeleted);
        });

        // Configure ApplicationRole: table name and Description
        modelBuilder.Entity<ApplicationRole>(builder =>
        {
            builder.ToTable("Roles");
            builder.Property(r => r.Description).HasMaxLength(500);
        });

        // Configure RefreshToken: custom entity stored alongside Identity tables
        modelBuilder.Entity<UserRefreshToken>(builder =>
        {
            builder.ToTable("RefreshTokens");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.TokenHash).IsRequired().HasMaxLength(128);
            builder.Property(t => t.ReplacedByTokenHash).HasMaxLength(128);
            builder.Property(t => t.CreatedByIp).HasMaxLength(64);
            builder.Property(t => t.Device).HasMaxLength(256);
            builder.HasIndex(t => t.TokenHash).IsUnique();
            builder.HasIndex(t => t.UserId);
        });
    }
}
