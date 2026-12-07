namespace MedRepTracking.Core.Features.Permissions.Queries.GetPermissions;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Permissions.Responses;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Roles.Read)]
public sealed record GetPermissionsQuery() : IQuery<IReadOnlyList<PermissionResponse>>;