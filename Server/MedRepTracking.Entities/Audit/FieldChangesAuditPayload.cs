namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Reusable versioned payload for update events. Producers pass only allowlisted fields;
/// the serializer applies the central redaction policy before anything is persisted.
/// </summary>
public sealed record FieldChangesAuditPayload : AuditEventPayload
{
    private FieldChangesAuditPayload(IReadOnlyList<AuditFieldChange> changes, int schemaVersion)
    {
        Changes = changes;
        SchemaVersion = schemaVersion;
    }

    /// <summary>Allowlisted field changes recorded for this event.</summary>
    public IReadOnlyList<AuditFieldChange> Changes { get; }

    /// <summary>Creates a versioned change payload.</summary>
    public static FieldChangesAuditPayload Create(
        IEnumerable<AuditFieldChange> changes,
        int schemaVersion = 1)
    {
        ArgumentNullException.ThrowIfNull(changes);

        if (schemaVersion < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(schemaVersion), "Schema version must be at least 1.");
        }

        var materialized = changes.ToArray();
        return new FieldChangesAuditPayload(materialized, schemaVersion);
    }
}
