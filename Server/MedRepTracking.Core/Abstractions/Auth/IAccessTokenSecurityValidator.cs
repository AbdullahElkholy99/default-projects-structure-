namespace MedRepTracking.Core.Abstractions.Auth;

/// <summary>Reason an access token failed authoritative server-side validation.</summary>
public enum AccessTokenSecurityFailure
{
    None = 0,
    MissingSubject,
    InvalidSubject,
    MissingSecurityStamp,
    UserNotFound,
    UserDeleted,
    UserInactive,
    UserLocked,
    StampMismatch,
}

/// <summary>
/// Validates an already-signed access token against current server-side account state.
/// The database is authoritative; no local or distributed cache may be used here because
/// that would allow stale authorization decisions on other API instances.
/// </summary>
public interface IAccessTokenSecurityValidator
{
    Task<AccessTokenSecurityFailure> ValidateAsync(
        Guid? userId,
        string? securityStampClaim,
        bool hasSecurityStampClaim,
        CancellationToken cancellationToken = default);
}
