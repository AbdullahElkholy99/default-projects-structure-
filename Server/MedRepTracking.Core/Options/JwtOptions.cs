namespace MedRepTracking.Core.Options;

/// <summary>Shared JWT settings, used by both the token service (Infrastructure) and the API.</summary>
public sealed class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string Secret { get; set; } = string.Empty;

    public int AccessTokenExpirationMinutes { get; set; } = 30;

    public int RefreshTokenExpirationDays { get; set; } = 7;

    public bool ValidateIssuer { get; set; } = true;

    public bool ValidateAudience { get; set; } = true;

    public bool ValidateLifetime { get; set; } = true;

    public bool ValidateIssuerSigningKey { get; set; } = true;

    /// <summary>
    /// When enabled (the default), every access token is checked against current user state
    /// and its <c>secstamp</c> claim before the request is authorized.
    /// </summary>
    public bool RequireSecurityStampValidation { get; set; } = true;
}