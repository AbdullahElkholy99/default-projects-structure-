namespace MedRepTracking.Core.Features.Users.Queries.GetUserById;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Read)]
public sealed record GetUserByIdQuery(Guid Id) : IQuery<UserDetailResponse>;