namespace MedRepTracking.Entities.Models.Users;

/// <summary>Hashed token used to reset a password through the email flow.</summary>
public class PasswordResetToken
{
    protected PasswordResetToken()
    {
    }

    public Guid Id { get; protected set; } = Guid.NewGuid();

    public Guid UserId { get; protected set; }

    public string TokenHash { get; protected set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; protected set; }

    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UsedAt { get; protected set; }

    public ApplicationUser User { get; protected set; } = null!;

    public static PasswordResetToken Create(Guid userId, string tokenHash, DateTimeOffset expiresAt) => new()
    {
        UserId = userId,
        TokenHash = tokenHash,
        ExpiresAt = expiresAt,
    };

    public bool IsValidAt(DateTimeOffset utcNow, string tokenHash) =>
        !UsedAt.HasValue
        && ExpiresAt > utcNow
        && TokenHash == tokenHash;

    public void MarkUsed(DateTimeOffset utcNow) => UsedAt = utcNow;
}