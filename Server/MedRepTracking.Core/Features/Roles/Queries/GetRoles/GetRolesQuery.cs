namespace MedRepTracking.Core.Features.Roles.Queries.GetRoles;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Roles.Responses;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Roles.Read)]
public sealed record GetRolesQuery() : IQuery<IReadOnlyList<RoleResponse>>;