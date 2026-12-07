namespace MedRepTracking.Core.Features.Auth.Responses;

/// <summary>Access + refresh token pair issued after successful authentication.</summary>
public sealed record TokenPairResponse(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAtUtc);

/// <summary>
/// Login outcome. When <see cref="RequiresTwoFactor"/> is true no tokens are returned and the
/// client must retry with a TOTP code.
/// </summary>
public sealed record LoginResult(bool RequiresTwoFactor, TokenPairResponse? Tokens);

/// <summary>Public identity of the signed-in user, for client caches.</summary>
public sealed record UserAuthView(
    Guid Id,
    string UserName,
    string Email,
    string? FirstName,
    string? LastName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

/// <summary>Two-factor enrollment payload. The secret is shown exactly once, with the QR code.</summary>
public sealed record TwoFactorSetupResult(string Secret, string ProvisioningUri, string QrCodeBase64);

/// <summary>
/// Confirmation payload. Recovery codes are returned only once, immediately after enrollment.
/// </summary>
public sealed record TwoFactorVerificationResult(IReadOnlyList<string> RecoveryCodes);