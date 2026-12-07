namespace MedRepTracking.Core.Features.Roles.Commands.AssignPermissionsToRole;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Roles.AssignPermissions)]
public sealed record AssignPermissionsToRoleCommand(Guid RoleId, IReadOnlyList<Guid> PermissionIds) : ICommand;