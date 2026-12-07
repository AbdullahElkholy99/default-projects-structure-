namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Explicit allowlist of field names permitted in old/new change tracking. Secret-like fields
/// can never be added here because <see cref="IsSensitiveFieldName"/> is checked first.
/// </summary>
public static class AuditFieldAllowlist
{
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        "DisplayName",
        "FirstName",
        "LastName",
        "UserName",
        "Email",
        "PhoneNumber",
        "Status",
        "PreviousStatus",
        "NewStatus",
        "Roles",
        "Permissions",
        "RejectionReason",
        "ContactId",
        "DayPeriod",
        "DistanceFromSavedLocationMeters",
        "EntityType",
        "EntityId",
    };

    private static readonly string[] SensitiveMarkers =
    {
        "password", "passwd", "token", "secret", "apikey", "cookie", "authorization",
        "connectionstring", "credential", "cardnumber", "creditcard", "cvv", "privatekey",
        "securitystamp", "twofactor", "totp", "otp", "recoverycode",
    };

    /// <summary>True when the field may be recorded in an audit change entry.</summary>
    public static bool IsAllowed(string? fieldName)
    {
        if (string.IsNullOrWhiteSpace(fieldName))
        {
            return false;
        }

        var normalized = Normalize(fieldName);
        return !IsSensitiveFieldName(normalized) && Allowed.Contains(normalized);
    }

    /// <summary>Case- and separator-insensitive detection of secret-like field names.</summary>
    public static bool IsSensitiveFieldName(string? fieldName)
    {
        if (string.IsNullOrWhiteSpace(fieldName))
        {
            return false;
        }

        var normalized = Normalize(fieldName);
        return SensitiveMarkers.Any(marker => normalized.Contains(marker, StringComparison.Ordinal));
    }

    private static string Normalize(string value)
    {
        var chars = value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray();
        return new string(chars);
    }
}
