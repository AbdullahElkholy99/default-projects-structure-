namespace MedRepTracking.Core.Abstractions;

using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Models.Permissions;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Entities.Models.Users;

public interface IPrivilegeDelegationService
{
    Task<Result> CanAssignRoleAsync(ApplicationUser actor, ApplicationUser target, ApplicationRole roleToAssign, CancellationToken cancellationToken = default);
    Task<Result> CanAssignDirectPermissionsAsync(ApplicationUser actor, ApplicationUser target, IReadOnlyCollection<Permission> permissions, CancellationToken cancellationToken = default);
    Task<Result> CanAssignRolePermissionsAsync(ApplicationUser actor, ApplicationRole targetRole, IReadOnlyCollection<Permission> permissions, CancellationToken cancellationToken = default);
    Task<Result> CanCreateUserWithRoleAsync(ApplicationUser actor, ApplicationRole roleToAssign, CancellationToken cancellationToken = default);
    Task<Result> CanModifyUserSecurityStateAsync(ApplicationUser actor, ApplicationUser target, bool affectsUsableAdminPopulation = false, CancellationToken cancellationToken = default);
}
