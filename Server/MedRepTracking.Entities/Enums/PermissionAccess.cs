namespace MedRepTracking.Entities.Enums;

/// <summary>
/// Access level of a direct permission grant on a user (override on top of role permissions).
/// </summary>
public enum PermissionAccess
{
    Allow = 1,
    Deny = 2,
}
