namespace MedRepTracking.Core.Abstractions;

using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;

public interface IUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> GetByExternalLoginAsync(string provider, string providerKey, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default);

    Task<PagedResult<ApplicationUser>> GetPageAsync(
        int pageNumber,
        int pageSize,
        string? search,
        UserStatus? status,
        string? role = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates the user with a password and exactly one known Identity role atomically.
    /// A zero-role or multi-role request is rejected before any user row is persisted.
    /// </summary>
    Task<IdentityResult> CreateAsync(
        ApplicationUser user,
        string password,
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default);

    /// <summary>Resets the password through Identity (no current password required).</summary>
    Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string newPassword, CancellationToken cancellationToken = default);

    /// <summary>Rotates the Identity security stamp so previously issued access tokens become stale.</summary>
    Task UpdateSecurityStampAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRoleNamesAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationRole>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    /// <summary>Role names for a batch of users, keyed by user id (avoids N+1 queries).</summary>
    Task<IReadOnlyDictionary<Guid, IReadOnlyList<string>>> GetRoleNamesForUsersAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts active, non-deleted, non-locked users in the specified role.
    /// When <paramref name="lockForUpdate"/> is true on a relational provider, matching rows are locked for the
    /// current transaction to protect last-admin invariants.
    /// </summary>
    Task<int> CountActiveUsersInRoleAsync(string roleName, bool lockForUpdate = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the user's role membership with exactly one known role.
    /// Serialized per user on relational providers.
    /// </summary>
    Task SetRolesAsync(ApplicationUser user, IEnumerable<string> roleNames, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assigns a role only when the user currently has no roles. Kept as a defensive primitive;
    /// normal creation paths use <see cref="CreateAsync"/> to avoid a zero-role window.
    /// </summary>
    Task AddToRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken = default);

    Task AddExternalLoginAsync(
        ApplicationUser user,
        string provider,
        string providerKey,
        CancellationToken cancellationToken = default);

    /// <summary>Reloads a tracked user and its original concurrency-token values from the database.</summary>
    Task ReloadAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    void Update(ApplicationUser user);

    void Remove(ApplicationUser user);
}
