namespace MedRepTracking.Core.Abstractions.Auth;

using Microsoft.AspNetCore.Identity;

/// <summary>
/// Verifies a login password outside the ambient MediatR command transaction.
/// Identity's failed-access counter and lockout timestamp must survive a failed
/// <c>LoginCommand</c> result, so the implementation owns a short-lived, isolated
/// persistence boundary for exactly one user row.
/// </summary>
public interface ILoginAttemptVerifier
{
    Task<SignInResult> VerifyPasswordAndPersistFailureAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default);
}
