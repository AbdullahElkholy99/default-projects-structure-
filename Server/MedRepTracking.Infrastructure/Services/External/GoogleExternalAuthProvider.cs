namespace MedRepTracking.Infrastructure.Services.External;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

/// <summary>Validates Google OIDC id_tokens against Google's discovery metadata + JWKS.</summary>
public sealed class GoogleExternalAuthProvider : IExternalAuthProvider
{
    private const string MetadataAddress = "https://accounts.google.com/.well-known/openid-configuration";

    private readonly ExternalAuthOptions.GoogleOptions _options;

    public GoogleExternalAuthProvider(IOptions<ExternalAuthOptions> options) => _options = options.Value.Google;

    public string ProviderName => "Google";

    public async Task<ExternalAuthUser> ValidateAsync(string idToken, CancellationToken cancellationToken = default)
    {
        var configuration = await OpenIdConnectConfigurationRetriever.GetAsync(
            MetadataAddress,
            new HttpDocumentRetriever(),
            cancellationToken);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = configuration.Issuer,
            ValidateAudience = true,
            ValidAudience = _options.ClientId,
            ValidateLifetime = true,
            IssuerSigningKeys = configuration.SigningKeys,
            ClockSkew = TimeSpan.FromMinutes(2),
        };

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(idToken, validationParameters);

        if (!result.IsValid || result.ClaimsIdentity is null)
        {
            throw new InvalidOperationException("Google id_token validation failed.");
        }

        var claims = result.ClaimsIdentity;
        var subject = claims.FindFirst("sub")?.Value;
        var email = claims.FindFirst("email")?.Value;

        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("Google id_token is missing 'sub' or 'email' claims.");
        }

        return new ExternalAuthUser(
            ProviderName,
            subject,
            email,
            claims.FindFirst("name")?.Value,
            claims.FindFirst("picture")?.Value);
    }
}