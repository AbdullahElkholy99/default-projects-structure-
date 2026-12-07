namespace MedRepTracking.Core.Features.Users.Commands.UpdateUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Update)]
public sealed record UpdateUserCommand(
    Guid Id,
    string? FirstName,
    string? LastName,
    string? PhoneNumber) : ICommand;