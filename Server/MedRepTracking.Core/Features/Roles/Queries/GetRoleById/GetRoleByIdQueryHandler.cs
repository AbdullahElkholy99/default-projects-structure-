namespace MedRepTracking.Core.Features.Roles.Queries.GetRoleById;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Features.Roles.Responses;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, Result<RoleDetailResponse>>
{
    private readonly IRoleRepository _roles;
    private readonly IPermissionRepository _permissions;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public GetRoleByIdQueryHandler(
        IRoleRepository roles,
        IPermissionRepository permissions,
        IStringLocalizer<SharedResources> localizer)
    {
        _roles = roles;
        _permissions = permissions;
        _localizer = localizer;
    }

    public async Task<Result<RoleDetailResponse>> Handle(GetRoleByIdQuery query, CancellationToken cancellationToken)
    {
        var role = await _roles.GetByIdAsync(query.Id, cancellationToken);
        if (role is null)
        {
            return Result.Failure<RoleDetailResponse>(Error.NotFound(
                "RoleNotExist",
                _localizer[SharedResourcesKeys.RoleNotExist]));
        }

        var permissionNames = await _roles.GetPermissionsByRoleAsync(query.Id, cancellationToken);
        var nameSet = permissionNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var permissionIds = (await _permissions.GetAllAsync(cancellationToken))
            .Where(permission => nameSet.Contains(permission.Name))
            .OrderBy(permission => permission.Name)
            .Select(permission => permission.Id)
            .ToArray();

        return Result.Success(new RoleDetailResponse(
            role.Id,
            role.Name ?? string.Empty,
            role.Description,
            role.IsSystem,
            permissionIds,
            permissionNames));
    }
}
