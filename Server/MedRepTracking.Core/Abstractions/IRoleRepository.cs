namespace MedRepTracking.Core.Abstractions;

using MedRepTracking.Entities.Models.Roles;

public interface IRoleRepository
{
    Task<ApplicationRole?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ApplicationRole?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationRole>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> IsInUseAsync(Guid roleId, CancellationToken cancellationToken = default);

    Task AddAsync(ApplicationRole role, CancellationToken cancellationToken = default);

    /// <summary>Permission names assigned to the role through Identity role claims.</summary>
    Task<IReadOnlyList<string>> GetPermissionsByRoleAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>Replaces the role's permission claims with exactly the supplied permission names.</summary>
    Task SetPermissionsAsync(Guid roleId, IEnumerable<string> permissionNames, CancellationToken cancellationToken = default);

    void Update(ApplicationRole role);

    void Remove(ApplicationRole role);
}
