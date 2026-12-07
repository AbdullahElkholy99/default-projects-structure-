namespace MedRepTracking.Core.Features.Users.Commands.UploadProfileImage;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Entities.Models.Permissions;

/// <summary>Uploads and replaces the profile image of the signed-in user only.</summary>
[Authorize(Permissions = Permissions.Profile.UpdateOwn)]
public sealed record UploadProfileImageCommand(ProfileImageUpload? File) : ICommand<ProfileImageResponse>;
