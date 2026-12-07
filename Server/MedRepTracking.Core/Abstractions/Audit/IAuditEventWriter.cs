namespace MedRepTracking.Core.Abstractions.Audit;

using MedRepTracking.Entities.Audit;

/// <summary>
/// Stages an audit event for persistence within the caller's existing scoped unit of work.
/// Implementations must never open a separate DbContext/transaction, call SaveChanges, or
/// publish fire-and-forget work for mandatory business audit events.
/// </summary>
public interface IAuditEventWriter
{
    /// <summary>Stages a validated audit event in the current business transaction.</summary>
    Task WriteAsync(AuditEventEnvelope auditEvent, CancellationToken cancellationToken = default);
}
