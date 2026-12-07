namespace MedRepTracking.Core.Features.Users.Commands.ActivateUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Activate)]
public sealed record ActivateUserCommand(Guid Id) : ICommand;