namespace MedRepTracking.Core.Features.Users.Commands.DeleteUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Delete)]
public sealed record DeleteUserCommand(Guid Id) : ICommand;