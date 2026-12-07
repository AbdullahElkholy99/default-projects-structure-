namespace MedRepTracking.Entities.Audit;

/// <summary>Approved audit retention policy, to be enforced by a later cleanup service.</summary>
public static class AuditRetention
{
    /// <summary>Number of days audit events are retained.</summary>
    public const int RetentionDays = 365;
}
