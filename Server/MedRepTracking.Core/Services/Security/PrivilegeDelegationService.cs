namespace MedRepTracking.Core.Services.Security;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Permissions;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Entities.Models.Users;
using Microsoft.Extensions.Localization;

public sealed class PrivilegeDelegationService : IPrivilegeDelegationService
{
    private static readonly HashSet<string> ProtectedRoleNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ApplicationRoleNames.SuperAdmin,
        ApplicationRoleNames.Admin,
    };

    private static readonly HashSet<string> SuperAdminOnlyRoleNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ApplicationRoleNames.SuperAdmin,
    };

    private enum PermissionDelegationTier
    {
        SuperAdminOnly = 0,
        AdminOnly = 1,
        ManagerDelegatable = 2,
    }

    // Explicit delegation classification. Unknown permissions default to DENY.
    private static readonly Dictionary<string, PermissionDelegationTier> PermissionDelegation = new(StringComparer.OrdinalIgnoreCase)
    {
        [Permissions.ManagePermissions] = PermissionDelegationTier.SuperAdminOnly,
        [Permissions.Users.ManageRoles] = PermissionDelegationTier.SuperAdminOnly,
        [Permissions.Roles.AssignPermissions] = PermissionDelegationTier.SuperAdminOnly,
        [Permissions.Auth.Impersonate] = PermissionDelegationTier.SuperAdminOnly,

        [Permissions.Roles.Create] = PermissionDelegationTier.AdminOnly,
        [Permissions.Roles.Update] = PermissionDelegationTier.AdminOnly,
        [Permissions.Roles.Delete] = PermissionDelegationTier.AdminOnly,
        [Permissions.Users.Delete] = PermissionDelegationTier.AdminOnly,

        [Permissions.Users.Read] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Users.Create] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Users.Update] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Users.Activate] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Users.Lock] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Users.ResetPassword] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Roles.Read] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Profile.ReadOwn] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Profile.UpdateOwn] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Files.Upload] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Files.Read] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Files.Delete] = PermissionDelegationTier.ManagerDelegatable,
        [Permissions.Audit.Read] = PermissionDelegationTier.ManagerDelegatable,
    };

    private readonly IUserRepository _users;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public PrivilegeDelegationService(IUserRepository users, IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _localizer = localizer;
    }

    public async Task<Result> CanAssignRoleAsync(
        ApplicationUser actor,
        ApplicationUser target,
        ApplicationRole roleToAssign,
        CancellationToken cancellationToken = default)
    {
        if (actor.Id == target.Id)
            return Forbidden("Security.SelfElevationDenied", "You cannot modify your own role assignments.");

        var actorRoles = await _users.GetRoleNamesAsync(actor, cancellationToken);
        var targetRoles = await _users.GetRoleNamesAsync(target, cancellationToken);
        var actorIsSuperAdmin = IsSuperAdmin(actorRoles);
        var actorIsAdmin = actorRoles.Contains(ApplicationRoleNames.Admin, StringComparer.OrdinalIgnoreCase);
        var targetIsSuperAdmin = IsSuperAdmin(targetRoles);
        var newRoleName = roleToAssign.Name ?? string.Empty;

        if (targetIsSuperAdmin && !actorIsSuperAdmin)
            return Forbidden("Security.ProtectedRoleDenied", "Only a SuperAdmin can modify a SuperAdmin account.");

        if (SuperAdminOnlyRoleNames.Contains(newRoleName) && !actorIsSuperAdmin)
            return Forbidden("Security.SuperAdminAssignmentDenied", "Only a SuperAdmin can assign the SuperAdmin role.");

        // Protected roles (Admin/Manager) can be assigned only by SuperAdmin or Admin, never by Manager.
        if (ProtectedRoleNames.Contains(newRoleName) && !actorIsSuperAdmin && !actorIsAdmin)
            return Forbidden("Security.ProtectedRoleAssignmentDenied", "You are not authorized to assign this protected role.");

        if (targetIsSuperAdmin && !string.Equals(newRoleName, ApplicationRoleNames.SuperAdmin, StringComparison.OrdinalIgnoreCase))
        {
            var activeSuperAdmins = await _users.CountActiveUsersInRoleAsync(ApplicationRoleNames.SuperAdmin, lockForUpdate: true, cancellationToken);
            if (activeSuperAdmins <= 1)
                return Forbidden("Security.LastSuperAdminProtected", "The last active SuperAdmin account cannot be removed or demoted.");
        }

        return Result.Success();
    }

    public async Task<Result> CanAssignDirectPermissionsAsync(
        ApplicationUser actor,
        ApplicationUser target,
        IReadOnlyCollection<Permission> permissions,
        CancellationToken cancellationToken = default)
    {
        if (actor.Id == target.Id)
            return Forbidden("Security.SelfElevationDenied", "You cannot modify your own direct permissions.");

        var actorRoles = await _users.GetRoleNamesAsync(actor, cancellationToken);
        var targetRoles = await _users.GetRoleNamesAsync(target, cancellationToken);
        var actorIsSuperAdmin = IsSuperAdmin(actorRoles);
        var actorIsAdmin = actorRoles.Contains(ApplicationRoleNames.Admin, StringComparer.OrdinalIgnoreCase);

        if (IsSuperAdmin(targetRoles) && !actorIsSuperAdmin)
            return Forbidden("Security.ProtectedRoleDenied", "Only a SuperAdmin can modify a SuperAdmin account.");

        if (actorIsSuperAdmin)
            return Result.Success();

        return ValidatePermissionDelegation(actorIsAdmin, permissions);
    }

    public async Task<Result> CanAssignRolePermissionsAsync(
        ApplicationUser actor,
        ApplicationRole targetRole,
        IReadOnlyCollection<Permission> permissions,
        CancellationToken cancellationToken = default)
    {
        var actorRoles = await _users.GetRoleNamesAsync(actor, cancellationToken);
        var actorIsSuperAdmin = IsSuperAdmin(actorRoles);
        var actorIsAdmin = actorRoles.Contains(ApplicationRoleNames.Admin, StringComparer.OrdinalIgnoreCase);
        var targetRoleName = targetRole.Name ?? string.Empty;

        if (ProtectedRoleNames.Contains(targetRoleName) && !actorIsSuperAdmin)
            return Forbidden("Security.ProtectedRoleDenied", "Only a SuperAdmin can modify permissions for protected administrative roles.");

        if (actorIsSuperAdmin)
            return Result.Success();

        return ValidatePermissionDelegation(actorIsAdmin, permissions);
    }

    private Result ValidatePermissionDelegation(bool actorIsAdmin, IReadOnlyCollection<Permission> permissions)
    {
        var requested = permissions.Select(p => p.Name).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        foreach (var permission in requested)
        {
            if (!PermissionDelegation.TryGetValue(permission, out var tier))
            {
                return Forbidden(
                    "Security.UnknownPermissionDenied",
                    "Unknown or unclassified permissions cannot be delegated.");
            }

            var allowed = tier switch
            {
                PermissionDelegationTier.ManagerDelegatable => true, // Admin also allowed
                PermissionDelegationTier.AdminOnly => actorIsAdmin,
                PermissionDelegationTier.SuperAdminOnly => false,
                _ => false
            };

            if (!allowed)
            {
                return Forbidden(
                    "Security.SensitivePermissionDenied",
                    "You are not authorized to grant or modify one or more protected permissions.");
            }
        }

        return Result.Success();
    }

    public async Task<Result> CanCreateUserWithRoleAsync(
        ApplicationUser actor,
        ApplicationRole roleToAssign,
        CancellationToken cancellationToken = default)
    {
        var actorRoles = await _users.GetRoleNamesAsync(actor, cancellationToken);
        var actorIsSuperAdmin = IsSuperAdmin(actorRoles);
        var actorIsAdmin = actorRoles.Contains(ApplicationRoleNames.Admin, StringComparer.OrdinalIgnoreCase);
        var roleName = roleToAssign.Name ?? string.Empty;

        if (SuperAdminOnlyRoleNames.Contains(roleName) && !actorIsSuperAdmin)
            return Forbidden("Security.SuperAdminAssignmentDenied", "Only a SuperAdmin can create a SuperAdmin account.");

        // Admin may provision protected non-SuperAdmin roles through existing admin flows; Manager may not.
        if (ProtectedRoleNames.Contains(roleName) && !actorIsSuperAdmin && !actorIsAdmin)
            return Forbidden("Security.ProtectedRoleAssignmentDenied", "You are not authorized to create an account with this protected role.");

        return Result.Success();
    }

    public async Task<Result> CanModifyUserSecurityStateAsync(
        ApplicationUser actor,
        ApplicationUser target,
        bool affectsUsableAdminPopulation = false,
        CancellationToken cancellationToken = default)
    {
        var actorRoles = await _users.GetRoleNamesAsync(actor, cancellationToken);
        var targetRoles = await _users.GetRoleNamesAsync(target, cancellationToken);
        var actorIsSuperAdmin = IsSuperAdmin(actorRoles);
        var targetIsSuperAdmin = IsSuperAdmin(targetRoles);

        if (targetIsSuperAdmin && !actorIsSuperAdmin)
            return Forbidden("Security.ProtectedRoleDenied", "Only a SuperAdmin can modify a SuperAdmin account.");

        if (targetIsSuperAdmin && affectsUsableAdminPopulation)
        {
            var activeSuperAdmins = await _users.CountActiveUsersInRoleAsync(ApplicationRoleNames.SuperAdmin, lockForUpdate: true, cancellationToken);
            if (activeSuperAdmins <= 1)
                return Forbidden("Security.LastSuperAdminProtected", "The last active SuperAdmin account cannot be removed, deactivated, locked, or demoted.");
        }

        return Result.Success();
    }

    private static bool IsSuperAdmin(IReadOnlyList<string> roles)
        => roles.Contains(ApplicationRoleNames.SuperAdmin, StringComparer.OrdinalIgnoreCase);

    private Result Forbidden(string code, string message)
        => Result.Failure(Error.Forbidden(code, message));
}

