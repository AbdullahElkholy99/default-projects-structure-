namespace MedRepTracking.Core.Options;

/// <summary>Policy for authenticator enrollment and one-time recovery codes.</summary>
public sealed class MfaOptions
{
    /// <summary>How long a server-held, unconfirmed enrollment secret remains valid.</summary>
    public int PendingEnrollmentTtlMinutes { get; set; } = 10;

    /// <summary>Number of one-time recovery codes issued after successful enrollment.</summary>
    public int RecoveryCodeCount { get; set; } = 10;
}
