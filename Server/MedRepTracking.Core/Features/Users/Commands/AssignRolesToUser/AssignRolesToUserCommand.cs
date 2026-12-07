namespace MedRepTracking.Core.Features.Users.Commands.AssignRolesToUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.ManageRoles)]
public sealed record AssignRolesToUserCommand(Guid UserId, IReadOnlyList<Guid> RoleIds) : ICommand;