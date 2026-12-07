namespace MedRepTracking.Core.Features.Roles.Commands.UpdateRole;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Roles.Update)]
public sealed record UpdateRoleCommand(Guid Id, string? Description) : ICommand;