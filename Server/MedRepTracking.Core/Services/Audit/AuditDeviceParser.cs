namespace MedRepTracking.Core.Services.Audit;

using System.Text.RegularExpressions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Entities.Audit;

/// <summary>
/// Best-effort User-Agent parser. It intentionally returns nulls instead of guessing when a
/// hint is absent, and has no external dependency.
/// </summary>
public sealed class AuditDeviceParser : IAuditDeviceParser
{
    private static readonly Regex VersionPattern = new(
        @"(?:Edg|Firefox|Chrome|Version|OPR|MSIE)/(\d+(?:\.\d+)*)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <inheritdoc />
    public AuditDeviceInfo Parse(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
        {
            return new AuditDeviceInfo(null, null, null, null);
        }

        var agent = userAgent.Trim();

        return new AuditDeviceInfo(
            ParseDeviceType(agent),
            ParseOperatingSystem(agent),
            ParseBrowser(agent, out var version),
            version);
    }

    private static string? ParseDeviceType(string agent)
    {
        if (agent.Contains("ipad", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("tablet", StringComparison.OrdinalIgnoreCase))
        {
            return "Tablet";
        }

        if (agent.Contains("iphone", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("android", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("mobile", StringComparison.OrdinalIgnoreCase))
        {
            return "Mobile";
        }

        return agent.Contains("windows", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("macintosh", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("linux", StringComparison.OrdinalIgnoreCase)
                ? "Desktop"
                : null;
    }

    private static string? ParseOperatingSystem(string agent)
    {
        if (agent.Contains("windows", StringComparison.OrdinalIgnoreCase)) return "Windows";
        if (agent.Contains("iphone", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("ipad", StringComparison.OrdinalIgnoreCase)) return "iOS";
        if (agent.Contains("android", StringComparison.OrdinalIgnoreCase)) return "Android";
        if (agent.Contains("mac os x", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("macintosh", StringComparison.OrdinalIgnoreCase)) return "macOS";
        if (agent.Contains("linux", StringComparison.OrdinalIgnoreCase)) return "Linux";
        return null;
    }

    private static string? ParseBrowser(string agent, out string? version)
    {
        version = null;

        string? browser;
        if (agent.Contains("edg/", StringComparison.OrdinalIgnoreCase))
        {
            browser = "Edge";
        }
        else if (agent.Contains("opr/", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("opera", StringComparison.OrdinalIgnoreCase))
        {
            browser = "Opera";
        }
        else if (agent.Contains("firefox/", StringComparison.OrdinalIgnoreCase))
        {
            browser = "Firefox";
        }
        else if (agent.Contains("chrome/", StringComparison.OrdinalIgnoreCase)
            || agent.Contains("crios/", StringComparison.OrdinalIgnoreCase))
        {
            browser = "Chrome";
        }
        else if (agent.Contains("safari/", StringComparison.OrdinalIgnoreCase))
        {
            browser = "Safari";
        }
        else
        {
            return null;
        }

        version = VersionPattern.Match(agent) is { Success: true } match ? match.Groups[1].Value : null;
        return browser;
    }
}
