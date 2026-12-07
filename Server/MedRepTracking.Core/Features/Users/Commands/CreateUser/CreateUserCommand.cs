namespace MedRepTracking.Core.Features.Users.Commands.CreateUser;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Create)]
public sealed record CreateUserCommand(
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,
    string? FirstName,
    string? LastName,
    string? PhoneNumber,
    IReadOnlyList<Guid> RoleIds) : ICommand<Guid>;