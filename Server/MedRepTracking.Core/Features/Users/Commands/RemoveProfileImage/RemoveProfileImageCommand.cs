namespace MedRepTracking.Core.Features.Users.Commands.RemoveProfileImage;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

/// <summary>Removes the profile image of the signed-in user only.</summary>
[Authorize(Permissions = Permissions.Profile.UpdateOwn)]
public sealed record RemoveProfileImageCommand() : ICommand;
