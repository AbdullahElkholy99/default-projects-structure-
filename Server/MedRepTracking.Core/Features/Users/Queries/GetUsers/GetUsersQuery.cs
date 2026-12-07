namespace MedRepTracking.Core.Features.Users.Queries.GetUsers;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.Read)]
public sealed record GetUsersQuery : PaginationParams, IQuery<PagedResult<UserResponse>>
{
    public string? Search { get; init; }

    public UserStatus? Status { get; init; }

    /// <summary>
    /// Optional role-name filter. When provided, only users in that role are returned.
    /// Unknown/empty values are treated as no filter.
    /// </summary>
    public string? Role { get; init; }
}