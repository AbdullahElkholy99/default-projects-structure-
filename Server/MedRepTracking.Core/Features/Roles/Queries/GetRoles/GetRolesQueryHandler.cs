namespace MedRepTracking.Core.Features.Roles.Queries.GetRoles;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Features.Roles.Responses;
using MedRepTracking.Core.Result;
using MediatR;

public sealed class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, Result<IReadOnlyList<RoleResponse>>>
{
    private readonly IRoleRepository _roles;

    public GetRolesQueryHandler(IRoleRepository roles) => _roles = roles;

    public async Task<Result<IReadOnlyList<RoleResponse>>> Handle(GetRolesQuery query, CancellationToken cancellationToken)
    {
        var roles = await _roles.GetAllAsync(cancellationToken);

        var response = new List<RoleResponse>(roles.Count);

        foreach (var role in roles)
        {
            var permissionNames = await _roles.GetPermissionsByRoleAsync(role.Id, cancellationToken);

            response.Add(new RoleResponse(
                role.Id,
                role.Name ?? string.Empty,
                role.Description,
                role.IsSystem,
                permissionNames));
        }

        return Result.Success<IReadOnlyList<RoleResponse>>(response);
    }
}
