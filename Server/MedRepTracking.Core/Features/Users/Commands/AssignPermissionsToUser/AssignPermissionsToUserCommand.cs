namespace MedRepTracking.Core.Features.Users.Commands.AssignPermissionsToUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.ManagePermissions)]
public sealed record AssignPermissionsToUserCommand(
    Guid UserId,
    IReadOnlyList<DirectPermissionAssignment> Assignments) : ICommand;

/// <summary>A direct permission grant/deny on a user, overriding role-inherited permissions.</summary>
public sealed record DirectPermissionAssignment(Guid PermissionId, PermissionAccess Access);