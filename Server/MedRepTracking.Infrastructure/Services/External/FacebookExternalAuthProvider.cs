namespace MedRepTracking.Infrastructure.Services.External;

using System.Text.Json;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Options;
using Microsoft.Extensions.Options;

/// <summary>
/// Validates Facebook client-side id_tokens via the Graph API debug_token endpoint and
/// fetches the Open Graph profile (name/email/picture).
/// </summary>
public sealed class FacebookExternalAuthProvider : IExternalAuthProvider
{
    private const string GraphApiBase = "https://graph.facebook.com";

    private readonly ExternalAuthOptions.FacebookOptions _options;
    private readonly HttpClient _httpClient;

    public FacebookExternalAuthProvider(IOptions<ExternalAuthOptions> options, HttpClient httpClient)
    {
        _options = options.Value.Facebook;
        _httpClient = httpClient;
    }

    public string ProviderName => "Facebook";

    public async Task<ExternalAuthUser> ValidateAsync(string idToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.AppId) || string.IsNullOrWhiteSpace(_options.AppSecret))
        {
            throw new InvalidOperationException("Facebook external auth is not configured.");
        }

        var appAccessToken = $"{_options.AppId}|{_options.AppSecret}";

        var debugUrl =
            $"{GraphApiBase}/debug_token?input_token={Uri.EscapeDataString(idToken)}"
            + $"&access_token={Uri.EscapeDataString(appAccessToken)}";

        using (var debugResponse = await _httpClient.GetAsync(debugUrl, cancellationToken))
        {
            debugResponse.EnsureSuccessStatusCode();

            var debugJson = await debugResponse.Content.ReadAsStringAsync(cancellationToken);
            using var debugDoc = JsonDocument.Parse(debugJson);
            var data = debugDoc.RootElement.GetProperty("data");

            if (!data.TryGetProperty("is_valid", out var isValid) || !isValid.GetBoolean())
            {
                throw new InvalidOperationException("Facebook id_token is not valid.");
            }

            var userId = data.TryGetProperty("user_id", out var userIdElement)
                ? userIdElement.GetString()
                : null;

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InvalidOperationException("Facebook id_token is missing 'user_id'.");
            }

            var infoUrl =
                $"{GraphApiBase}/{userId}?fields=id,name,email,picture&access_token={Uri.EscapeDataString(appAccessToken)}";

            using var infoResponse = await _httpClient.GetAsync(infoUrl, cancellationToken);
            infoResponse.EnsureSuccessStatusCode();

            var infoJson = await infoResponse.Content.ReadAsStringAsync(cancellationToken);
            using var infoDoc = JsonDocument.Parse(infoJson);
            var root = infoDoc.RootElement;

            var email = root.TryGetProperty("email", out var emailElement)
                ? emailElement.GetString()
                : null;

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException("Facebook did not return an email for this account.");
            }

            var pictureUrl = default(string);
            if (root.TryGetProperty("picture", out var picture)
                && picture.TryGetProperty("data", out var pictureData)
                && pictureData.TryGetProperty("url", out var pictureUrlElement))
            {
                pictureUrl = pictureUrlElement.GetString();
            }

            return new ExternalAuthUser(
                ProviderName,
                userId,
                email,
                root.TryGetProperty("name", out var nameElement) ? nameElement.GetString() : null,
                pictureUrl);
        }
    }
}