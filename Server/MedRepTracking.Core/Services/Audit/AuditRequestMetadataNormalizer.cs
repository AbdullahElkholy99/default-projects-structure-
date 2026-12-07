namespace MedRepTracking.Core.Services.Audit;

using System.Net;

/// <summary>
/// Pure normalization helpers shared by HTTP-backed request contexts. Keeping them here makes
/// the backend-owned IP and User-Agent rules testable without an HTTP dependency.
/// </summary>
public static class AuditRequestMetadataNormalizer
{
    /// <summary>Default maximum retained User-Agent length.</summary>
    public const int DefaultMaxUserAgentLength = 512;

    /// <summary>
    /// Canonicalizes an IPv4/IPv6 address from the server connection. Invalid or missing
    /// values become null. Forwarded headers are deliberately ignored.
    /// </summary>
    public static string? NormalizeIp(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : IPAddress.TryParse(value.Trim(), out var parsed) ? parsed.ToString() : null;

    /// <summary>Trims and caps a User-Agent; missing values stay null.</summary>
    public static string? NormalizeUserAgent(
        string? value,
        int maxLength = DefaultMaxUserAgentLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (maxLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLength));
        }

        var trimmed = value.Trim();
        return trimmed.Length > maxLength ? trimmed.Substring(0, maxLength) : trimmed;
    }
}
