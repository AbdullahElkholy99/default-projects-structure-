namespace MedRepTracking.Entities.Models.Users;

/// <summary>
/// Refresh token. Only the SHA-256 hash of the raw token value is persisted.
/// Rows are never deleted during rotation — they are revoked to enable reuse detection.
/// </summary>
public class UserRefreshToken
{
    protected UserRefreshToken()
    {
    }

    public Guid Id { get; protected set; } = Guid.NewGuid();

    public Guid UserId { get; protected set; }
    public ApplicationUser User { get; protected set; } = null!;

    public string TokenHash { get; protected set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; protected set; }

    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? RevokedAt { get; protected set; }

    /// <summary>Hash of the token that replaced this one (rotation chain).</summary>
    public string? ReplacedByTokenHash { get; protected set; }

    public string? CreatedByIp { get; protected set; }

    public string? Device { get; protected set; }

    public static UserRefreshToken Create(
        Guid userId,
        string tokenHash,
        DateTimeOffset expiresAt,
        string? createdByIp,
        string? device) => new()
        {
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            CreatedByIp = createdByIp,
            Device = device,
        };

    public bool IsActiveAt(DateTimeOffset utcNow) => RevokedAt is null && ExpiresAt > utcNow;

    public bool IsExpiredAt(DateTimeOffset utcNow) => ExpiresAt <= utcNow;

    /// <summary>True when the token was already revoked before the presented time (replay).</summary>
    public bool WasRevokedAt(DateTimeOffset presentedAt) => RevokedAt is not null && RevokedAt <= presentedAt;

    public void Revoke(DateTimeOffset utcNow, string? replacedByTokenHash = null)
    {
        if (RevokedAt is not null)
        {
            return;
        }

        RevokedAt = utcNow;
        ReplacedByTokenHash = replacedByTokenHash;
    }
}