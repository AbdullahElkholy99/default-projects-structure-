namespace MedRepTracking.Core.Features.Roles.Commands.CreateRole;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Roles.Create)]
public sealed record CreateRoleCommand(string Name, string? Description) : ICommand<Guid>;