namespace MedRepTracking.Core.Features.Users.Queries.GetUserById;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDetailResponse>>
{
    private readonly IUserRepository _users;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public GetUserByIdQueryHandler(
        IUserRepository users,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _localizer = localizer;
    }

    public async Task<Result<UserDetailResponse>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(query.Id, cancellationToken);
        if (user is null)
        {
            return Result.Failure<UserDetailResponse>(Error.NotFound(
                "UserIsNotFound",
                _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var roles = (await _users.GetRolesAsync(user, cancellationToken))
            .Select(role => new RoleRefResponse(role.Id, role.Name!))
            .DistinctBy(role => role.Id)
            .OrderBy(role => role.Name)
            .ToArray();

        var directPermissions = user.UserPermissions
            .Select(userPermission => new DirectPermissionResponse(
                userPermission.PermissionId,
                userPermission.Permission.Name,
                userPermission.Access))
            .OrderBy(permission => permission.PermissionName)
            .ToArray();

        return Result.Success(new UserDetailResponse(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.Status,
            user.EmailConfirmed,
            user.TwoFactorEnabled,
            user.LastLoginAt,
            user.LockoutEnd,
            user.CreatedAt,
            roles,
            directPermissions,
            null,
            null,
            null,
            null,
            null));
    }
}
