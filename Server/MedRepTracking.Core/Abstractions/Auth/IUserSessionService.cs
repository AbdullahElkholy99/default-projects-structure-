namespace MedRepTracking.Core.Abstractions.Auth;

/// <summary>
/// Centralizes revocation of every active refresh-token session for a single user.
/// Implementations must be strictly user-scoped and idempotent.
/// </summary>
public interface IUserSessionService
{
    /// <summary>Revokes all active refresh sessions for <paramref name="userId"/>.</summary>
    /// <returns>The number of sessions that were revoked by this call.</returns>
    Task<int> RevokeAllAsync(Guid userId, CancellationToken cancellationToken = default);
}
