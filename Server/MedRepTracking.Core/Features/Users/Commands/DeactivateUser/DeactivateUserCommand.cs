namespace MedRepTracking.Core.Features.Users.Commands.DeactivateUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Activate)]
public sealed record DeactivateUserCommand(Guid Id) : ICommand;