namespace MedRepTracking.Core.Abstractions.Auth;

/// <summary>
/// Owns the server-side pending authenticator enrollment for one user. Secrets are generated
/// outside this abstraction, protected before persistence, and never supplied by the client at
/// confirmation time.
/// </summary>
public interface IMfaEnrollmentService
{
    /// <summary>
    /// Replaces any existing pending enrollment for <paramref name="userId"/> with a protected
    /// copy of <paramref name="secret"/> that expires after the configured period.
    /// </summary>
    Task StartAsync(Guid userId, string secret, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates the outstanding enrollment with <paramref name="validateCode"/> and atomically
    /// consumes it. Returns the server-held secret only on success; expired, replaced, missing
    /// or invalid enrollments return <see langword="null"/>.
    /// </summary>
    Task<string?> TryConsumeValidAsync(
        Guid userId,
        Func<string, bool> validateCode,
        CancellationToken cancellationToken = default);

    /// <summary>Invalidates any pending enrollment for <paramref name="userId"/>.</summary>
    Task InvalidateAsync(Guid userId, CancellationToken cancellationToken = default);
}
