using System.Security.Claims;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Entities.Models.Permissions;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedRepTracking.Infrastructure.Data.Seed;

/// <summary>
/// Creates the system roles and keeps their permission claims in sync.
/// Permission claims are stored by permission <em>name</em> (e.g. <c>Users.Read</c>),
/// matching <c>RoleRepository.SetPermissionsAsync</c> and the effective-permission lookup.
/// </summary>
public sealed class RoleSeeder : IDataSeeder
{
    private const string PermissionClaimType = "permission";

    private readonly AppDbContext _db;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public RoleSeeder(AppDbContext db, RoleManager<ApplicationRole> roleManager)
    {
        _db = db;
        _roleManager = roleManager;
    }

    public int Order => 20;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        // PermissionSeeder (Order = 10) has already populated the catalog. Fall back to the
        // static list so roles still get their claims if the catalog read comes back empty.
        var catalog = await _db.Permissions
            .AsNoTracking()
            .Select(permission => permission.Name)
            .ToListAsync(cancellationToken);

        var knownPermissions = catalog.Count > 0
            ? catalog.ToHashSet(StringComparer.OrdinalIgnoreCase)
            : Permissions.All().ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in SystemRoles)
        {
            var role = await _roleManager.FindByNameAsync(definition.Name);

            if (role is null)
            {
                role = new ApplicationRole(definition.Name, definition.Description, isSystem: true);
                EnsureSucceeded(await _roleManager.CreateAsync(role));
            }

            var desired = definition.Permissions
                .Where(knownPermissions.Contains)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var currentClaims = (await _roleManager.GetClaimsAsync(role))
                .Where(claim => claim.Type == PermissionClaimType)
                .ToList();

            foreach (var claim in currentClaims.Where(claim => !desired.Contains(claim.Value)))
            {
                EnsureSucceeded(await _roleManager.RemoveClaimAsync(role, claim));
            }

            var current = currentClaims
                .Select(claim => claim.Value)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var permissionName in desired.Where(name => !current.Contains(name)))
            {
                EnsureSucceeded(await _roleManager.AddClaimAsync(
                    role,
                    new Claim(PermissionClaimType, permissionName)));
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Role seeding failed: {string.Join("; ", result.Errors.Select(error => error.Description))}");
        }
    }

    private static IReadOnlyList<SystemRoleDefinition> SystemRoles { get; } = new[]
    {
        new SystemRoleDefinition(
            ApplicationRoleNames.SuperAdmin,
            "Unrestricted access to every application capability.",
            Permissions.All()),

        new SystemRoleDefinition(
            ApplicationRoleNames.Admin,
            "Administrative access for user and role management.",
            new[]
            {
                Permissions.Users.Read,
                Permissions.Users.Create,
                Permissions.Users.Update,
                Permissions.Users.Delete,
                Permissions.Users.ManageRoles,
                Permissions.Users.Activate,
                Permissions.Users.Lock,
                Permissions.Users.ResetPassword,
                Permissions.Roles.Read,
                Permissions.Roles.Create,
                Permissions.Roles.Update,
                Permissions.Roles.Delete,
                Permissions.Roles.AssignPermissions,
                Permissions.ManagePermissions,
                Permissions.Profile.ReadOwn,
                Permissions.Profile.UpdateOwn,
                Permissions.Audit.Read,
            }),

        new SystemRoleDefinition(
            ApplicationRoleNames.User,
            "Low-privilege self-service role used by registration and external login.",
            Array.Empty<string>()),
    };

    private sealed record SystemRoleDefinition(string Name, string Description, IReadOnlyList<string> Permissions);
}
