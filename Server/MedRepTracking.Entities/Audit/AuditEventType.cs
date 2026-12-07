namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Strongly typed, centrally defined audit event name in the form <c>Category.Action</c>.
/// Constructing an invalid name throws, so arbitrary strings cannot leak into audit events.
/// </summary>
public readonly record struct AuditEventType
{
    /// <summary>Creates an event type from its canonical <c>Category.Action</c> value.</summary>
    public AuditEventType(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("An audit event type is required.", nameof(value));
        }

        var parts = value.Split('.');
        if (parts.Length != 2
            || !Enum.TryParse(parts[0], ignoreCase: false, out AuditEventCategory category)
            || !Enum.IsDefined(category)
            || string.IsNullOrWhiteSpace(parts[1]))
        {
            throw new ArgumentException(
                $"Audit event types must use the 'Category.Action' convention with a known category. Received '{value}'.",
                nameof(value));
        }

        Value = value;
        Category = category;
        Action = parts[1];
    }

    /// <summary>Canonical <c>Category.Action</c> value.</summary>
    public string Value { get; }

    /// <summary>Category parsed from the event-type prefix.</summary>
    public AuditEventCategory Category { get; }

    /// <summary>Action portion of the event type.</summary>
    public string Action { get; }

    /// <summary>True when the value is non-empty and follows the naming convention.</summary>
    public bool IsDefined => !string.IsNullOrEmpty(Value);

    public override string ToString() => Value ?? string.Empty;
}
