namespace MedRepTracking.Core.Features.Permissions.Queries.GetPermissions;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Features.Permissions.Responses;
using MedRepTracking.Core.Result;
using MediatR;

public sealed class GetPermissionsQueryHandler
    : IRequestHandler<GetPermissionsQuery, Result<IReadOnlyList<PermissionResponse>>>
{
    private readonly IPermissionRepository _permissions;

    public GetPermissionsQueryHandler(IPermissionRepository permissions) => _permissions = permissions;

    public async Task<Result<IReadOnlyList<PermissionResponse>>> Handle(
        GetPermissionsQuery query,
        CancellationToken cancellationToken)
    {
        var permissions = await _permissions.GetAllAsync(cancellationToken);

        var response = permissions
            .Select(permission => new PermissionResponse(
                permission.Id,
                permission.Name,
                permission.Group,
                permission.Description))
            .ToList();

        return Result.Success<IReadOnlyList<PermissionResponse>>(response);
    }
}