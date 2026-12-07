namespace MedRepTracking.Entities.Models.Users;

/// <summary>
/// Server-held state for an in-progress authenticator enrollment. The secret is stored in
/// protected (encrypted) form and never accepted from the client at confirmation time.
/// At most one pending enrollment exists per user; replacing, confirming or cancelling it
/// removes the row.
/// </summary>
public sealed class TwoFactorPendingEnrollment
{
    private TwoFactorPendingEnrollment()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    /// <summary>Data-Protection ciphertext of the TOTP shared secret.</summary>
    public string ProtectedSecret { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset ExpiresAtUtc { get; private set; }

    public static TwoFactorPendingEnrollment Create(
        Guid userId,
        string protectedSecret,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A user id is required.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(protectedSecret))
        {
            throw new ArgumentException("A protected secret is required.", nameof(protectedSecret));
        }

        if (expiresAtUtc <= createdAtUtc)
        {
            throw new ArgumentException("The enrollment must expire after it is created.", nameof(expiresAtUtc));
        }

        return new TwoFactorPendingEnrollment
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProtectedSecret = protectedSecret,
            CreatedAtUtc = createdAtUtc,
            ExpiresAtUtc = expiresAtUtc,
        };
    }
}
