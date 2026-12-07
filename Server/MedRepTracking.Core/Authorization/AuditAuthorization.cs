namespace MedRepTracking.Core.Authorization;

/// <summary>
/// Central definition of audit-log read access. Admin and SuperAdmin are allowed;
/// other roles and unauthenticated callers are denied. No role or permission is created here.
/// </summary>
public static class AuditAuthorization
{
    /// <summary>Named ASP.NET authorization policy to register with the read APIs.</summary>
    public const string PolicyName = "AuditLogs.Read";

    /// <summary>Role expression for ASP.NET <c>[Authorize]</c> (comma separated).</summary>
    public const string ControllerRoles = "Admin,SuperAdmin";

    /// <summary>Role expression for the MediatR authorization behavior (pipe separated).</summary>
    public const string ApplicationRoles = "Admin|SuperAdmin";

    /// <summary>Roles allowed to read audit logs.</summary>
    public static readonly string[] AllowedRoles = { "Admin", "SuperAdmin" };

    /// <summary>True for an allowed role name, case-insensitively.</summary>
    public static bool IsAllowedRole(string? role) =>
        role is not null && AllowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase);

    /// <summary>True when at least one of the supplied roles is allowed.</summary>
    public static bool IsAllowed(IEnumerable<string?>? roles) =>
        roles is not null && roles.Any(IsAllowedRole);
}
