namespace MedRepTracking.Entities.Models.Users;

/// <summary>
/// One-time email token (email-confirmation / password-reset purposes). Only the hash is stored.
/// </summary>
public class EmailToken
{
    protected EmailToken()
    {
    }

    public Guid Id { get; protected set; } = Guid.NewGuid();

    public Guid UserId { get; protected set; }

    public string TokenHash { get; protected set; } = string.Empty;

    public string Purpose { get; protected set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; protected set; }

    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UsedAt { get; protected set; }

    public ApplicationUser User { get; protected set; } = null!;

    public static EmailToken Create(Guid userId, string tokenHash, string purpose, DateTimeOffset expiresAt) => new()
    {
        UserId = userId,
        TokenHash = tokenHash,
        Purpose = purpose,
        ExpiresAt = expiresAt,
    };

    public bool IsValidAt(DateTimeOffset utcNow, string tokenHash, string purpose) =>
        !UsedAt.HasValue
        && ExpiresAt > utcNow
        && TokenHash == tokenHash
        && Purpose == purpose;

    public void MarkUsed(DateTimeOffset utcNow) => UsedAt = utcNow;
}