namespace MedRepTracking.Core.Features.Users.Commands.UpdateProfile;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Profile.UpdateOwn)]
public sealed record UpdateProfileCommand(string? FirstName, string? LastName, string? PhoneNumber) : ICommand;