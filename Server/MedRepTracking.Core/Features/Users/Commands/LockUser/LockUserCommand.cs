namespace MedRepTracking.Core.Features.Users.Commands.LockUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Lock)]
public sealed record LockUserCommand(Guid Id, int LockoutMinutes = 0) : ICommand;