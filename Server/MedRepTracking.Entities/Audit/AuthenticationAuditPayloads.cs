namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Generic, non-sensitive classification of a rejected authentication attempt. Values never
/// contain an email, user name, raw request data or exception detail.
/// </summary>
public enum AuthenticationFailureCategory
{
    InvalidCredentials = 1,
    AccountInactive = 2,
    AccountLocked = 3,
    OtherRejection = 4,
    InvalidSecondFactor = 5,
}

/// <summary>Small allowlisted payload for a successful password sign-in.</summary>
public sealed record LoginSucceededAuditPayload : AuditEventPayload
{
    public string AuthenticationMethod { get; init; } = "Password";

    public static LoginSucceededAuditPayload Create(string authenticationMethod = "Password")
    {
        if (string.IsNullOrWhiteSpace(authenticationMethod))
        {
            throw new ArgumentException("An authentication method is required.", nameof(authenticationMethod));
        }

        return new LoginSucceededAuditPayload { AuthenticationMethod = authenticationMethod };
    }
}

/// <summary>Small allowlisted payload for a rejected sign-in attempt.</summary>
public sealed record LoginFailedAuditPayload : AuditEventPayload
{
    public string FailureCategory { get; init; } = string.Empty;

    public static LoginFailedAuditPayload Create(AuthenticationFailureCategory category) =>
        new() { FailureCategory = category.ToString() };
}

/// <summary>Small allowlisted payload for a successful refresh-token rotation.</summary>
public sealed record TokenRefreshedAuditPayload : AuditEventPayload
{
    public string Outcome { get; init; } = "Rotated";

    public static TokenRefreshedAuditPayload Create() => new();
}

/// <summary>
/// Small allowlisted payload for the real server-side refresh-token revocation that this
/// application uses as its sign-out action. No token value is included.
/// </summary>
public sealed record LogoutAuditPayload : AuditEventPayload
{
    public string RevocationScope { get; init; } = "RefreshToken";

    public static LogoutAuditPayload Create() => new();
}

/// <summary>Allowlisted payload for a centralized, user-scoped session revocation.</summary>
public sealed record SessionRevokedAuditPayload : AuditEventPayload
{
    public string RevocationScope { get; init; } = "AllUserRefreshTokens";

    public int RevokedSessionCount { get; init; }

    public static SessionRevokedAuditPayload Create(int revokedSessionCount) =>
        new() { RevokedSessionCount = revokedSessionCount };
}

/// <summary>Allowlisted payload for successful authenticator enrollment. No key material is included.</summary>
public sealed record MfaEnabledAuditPayload : AuditEventPayload
{
    public int IssuedCodeCount { get; init; }

    public static MfaEnabledAuditPayload Create(int issuedCodeCount) =>
        new() { IssuedCodeCount = issuedCodeCount };
}

/// <summary>Allowlisted payload for successful MFA removal. No proof values are included.</summary>
public sealed record MfaDisabledAuditPayload : AuditEventPayload
{
    public string ProofMethod { get; init; } = string.Empty;

    public int RevokedSessionCount { get; init; }

    public static MfaDisabledAuditPayload Create(string proofMethod, int revokedSessionCount) =>
        new() { ProofMethod = proofMethod, RevokedSessionCount = revokedSessionCount };
}
