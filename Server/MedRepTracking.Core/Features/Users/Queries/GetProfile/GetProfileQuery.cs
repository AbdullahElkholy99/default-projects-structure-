namespace MedRepTracking.Core.Features.Users.Queries.GetProfile;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Profile.ReadOwn)]
public sealed record GetProfileQuery() : IQuery<CurrentUserProfileResponse>;