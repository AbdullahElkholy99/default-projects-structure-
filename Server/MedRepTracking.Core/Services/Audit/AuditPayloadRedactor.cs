namespace MedRepTracking.Core.Services.Audit;

using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Entities.Audit;

/// <summary>
/// Central, reusable redaction policy for every audit payload. Sensitive properties are
/// removed entirely; token-like values and oversized strings are replaced. The policy is a
/// defence-in-depth measure and must be supplemented by producer-side allowlists.
/// </summary>
public sealed class AuditPayloadRedactor : IAuditPayloadRedactor
{
    private const string RedactedValue = "[REDACTED]";
    private const string TruncatedSuffix = "...[truncated]";
    private const int MaxDepth = 32;
    private const int MaxStringLength = 4000;

    private static readonly Regex JwtPattern = new(
        @"^eyJ[A-Za-z0-9_-]*\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex OpaqueTokenPattern = new(
        @"^[A-Za-z0-9+/=_-]{40,}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex CardPattern = new(
        @"^(?:\d[ -]?){13,19}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly HashSet<string> ExactSensitiveNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "passwordhash", "pwd", "pass", "passwd", "secret", "clientsecret",
        "accesstoken", "refreshtoken", "idtoken", "token", "tokens", "jwt", "bearer",
        "authorization", "proxyauthorization", "cookie", "setcookie", "apikey", "connectionstring",
        "cardnumber", "creditcard", "cvv", "cvc", "pin", "otp", "twofactorcode", "totpcode",
        "twofactorsecret", "totpsecret", "securitystamp", "privatekey", "credential", "credentials",
        "recoverycodes", "securityanswer",
    };

    private static readonly string[] SensitiveNameFragments =
    {
        "password", "passwd", "token", "secret", "apikey", "cookie", "authorization",
        "connectionstring", "credential", "cardnumber", "creditcard", "cvv", "privatekey",
        "securitystamp", "twofactor", "totp", "recoverycode",
    };

    private static readonly HashSet<string> PropertyNameCarriers = new(StringComparer.OrdinalIgnoreCase)
    {
        "field", "fieldname", "propertyname",
    };

    private static readonly HashSet<string> ChangeValueCarriers = new(StringComparer.OrdinalIgnoreCase)
    {
        "value", "oldvalue", "newvalue", "previousvalue", "currentvalue", "before", "after",
    };

    /// <inheritdoc />
    public JsonNode? Redact(JsonNode? payload) => RedactNode(payload, depth: 0);

    private static JsonNode? RedactNode(JsonNode? node, int depth)
    {
        if (node is null)
        {
            return null;
        }

        if (depth >= MaxDepth)
        {
            return JsonValue.Create(RedactedValue);
        }

        switch (node)
        {
            case JsonObject jsonObject:
                return RedactObject(jsonObject, depth);

            case JsonArray jsonArray:
                return RedactArray(jsonArray, depth);

            case JsonValue jsonValue:
                return RedactValue(jsonValue, node);

            default:
                return node;
        }
    }

    private static JsonObject RedactObject(JsonObject jsonObject, int depth)
    {
        var hasSensitiveFieldMarker = jsonObject.Any(property =>
            PropertyNameCarriers.Contains(property.Key)
            && property.Value is JsonValue fieldValue
            && fieldValue.TryGetValue<string>(out var fieldName)
            && AuditFieldAllowlist.IsSensitiveFieldName(fieldName));

        var sensitiveKeys = jsonObject
            .Where(property => IsSensitiveName(property.Key))
            .Select(property => property.Key)
            .ToArray();

        foreach (var key in sensitiveKeys)
        {
            jsonObject.Remove(key);
        }

        foreach (var property in jsonObject.ToArray())
        {
            if (PropertyNameCarriers.Contains(property.Key)
                && property.Value is JsonValue fieldValue
                && fieldValue.TryGetValue<string>(out var fieldName)
                && AuditFieldAllowlist.IsSensitiveFieldName(fieldName))
            {
                jsonObject[property.Key] = JsonValue.Create(RedactedValue);
                continue;
            }

            if (hasSensitiveFieldMarker && ChangeValueCarriers.Contains(property.Key))
            {
                jsonObject[property.Key] = JsonValue.Create(RedactedValue);
                continue;
            }

            var redactedChild = RedactNode(property.Value, depth + 1);
            if (redactedChild is null)
            {
                jsonObject[property.Key] = null;
            }
            else if (!ReferenceEquals(redactedChild, property.Value))
            {
                jsonObject[property.Key] = redactedChild;
            }
        }

        return jsonObject;
    }

    private static JsonArray RedactArray(JsonArray jsonArray, int depth)
    {
        for (var index = 0; index < jsonArray.Count; index++)
        {
            var current = jsonArray[index];
            var redactedChild = RedactNode(current, depth + 1);

            if (redactedChild is null)
            {
                jsonArray[index] = null;
            }
            else if (!ReferenceEquals(redactedChild, current))
            {
                jsonArray[index] = redactedChild;
            }
        }

        return jsonArray;
    }

    private static JsonNode? RedactValue(JsonValue jsonValue, JsonNode original)
    {
        if (!jsonValue.TryGetValue<string>(out var text) || string.IsNullOrEmpty(text))
        {
            return original;
        }

        if (IsSensitiveValue(text))
        {
            return JsonValue.Create(RedactedValue);
        }

        return text.Length > MaxStringLength
            ? JsonValue.Create(text.Substring(0, MaxStringLength) + TruncatedSuffix)
            : original;
    }

    private static bool IsSensitiveName(string propertyName)
    {
        var normalized = Normalize(propertyName);
        if (ExactSensitiveNames.Contains(normalized))
        {
            return true;
        }

        return SensitiveNameFragments.Any(fragment =>
            normalized.Contains(fragment, StringComparison.Ordinal));
    }

    private static bool IsSensitiveValue(string text)
    {
        var candidate = text.Trim();
        if (candidate.Length == 0)
        {
            return false;
        }

        if (candidate.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            || candidate.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase)
            || candidate.StartsWith("Digest ", StringComparison.OrdinalIgnoreCase)
            || candidate.StartsWith("-----BEGIN", StringComparison.Ordinal))
        {
            return true;
        }

        if (JwtPattern.IsMatch(candidate) || CardPattern.IsMatch(candidate))
        {
            return true;
        }

        if (candidate.Contains("Password=", StringComparison.OrdinalIgnoreCase)
            || candidate.Contains("Pwd=", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return OpaqueTokenPattern.IsMatch(candidate) && HasUpperLowerAndDigit(candidate);
    }

    private static bool HasUpperLowerAndDigit(string value)
    {
        var hasUpper = false;
        var hasLower = false;
        var hasDigit = false;

        foreach (var character in value)
        {
            if (char.IsUpper(character)) hasUpper = true;
            else if (char.IsLower(character)) hasLower = true;
            else if (char.IsDigit(character)) hasDigit = true;
        }

        return hasUpper && hasLower && hasDigit;
    }

    private static string Normalize(string value) =>
        new(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
}
