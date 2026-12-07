namespace MedRepTracking.Entities.Audit;

/// <summary>One allowlisted old/new value pair for an entity update audit payload.</summary>
public sealed record AuditFieldChange(string Field, string? OldValue, string? NewValue)
{
    /// <summary>Creates a change, rejecting unknown or secret-like field names.</summary>
    public static AuditFieldChange Create(string field, string? oldValue, string? newValue)
    {
        if (!AuditFieldAllowlist.IsAllowed(field))
        {
            throw new ArgumentException(
                $"Field '{field}' is not in the audit field allowlist or looks sensitive.",
                nameof(field));
        }

        return new AuditFieldChange(field, oldValue, newValue);
    }
}
