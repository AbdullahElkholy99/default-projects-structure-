namespace MedRepTracking.Entities.Models.Users;

using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Permissions;

/// <summary>
/// Direct permission grant/deny on a user, overriding the permissions inherited from roles.
/// </summary>
public class UserPermission
{
    public Guid UserId { get; set; }

    public Guid PermissionId { get; set; }

    public PermissionAccess Access { get; set; } = PermissionAccess.Allow;

    public ApplicationUser User { get; set; } = null!;

    public Permission Permission { get; set; } = null!;
}