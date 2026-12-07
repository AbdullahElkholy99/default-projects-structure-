namespace MedRepTracking.Core.Features.Roles.Commands.DeleteRole;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Roles.Delete)]
public sealed record DeleteRoleCommand(Guid Id) : ICommand;