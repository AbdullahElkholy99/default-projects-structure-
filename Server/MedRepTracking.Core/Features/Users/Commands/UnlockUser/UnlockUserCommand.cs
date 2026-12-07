namespace MedRepTracking.Core.Features.Users.Commands.UnlockUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Lock)]
public sealed record UnlockUserCommand(Guid Id) : ICommand;