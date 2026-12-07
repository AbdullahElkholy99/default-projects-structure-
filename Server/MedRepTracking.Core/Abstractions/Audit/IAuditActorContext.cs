namespace MedRepTracking.Core.Abstractions.Audit;

using MedRepTracking.Entities.Audit;

/// <summary>
/// Resolves the trusted actor of the current operation. Implementations must reuse the
/// existing authenticated identity abstraction, never a client-supplied user id.
/// </summary>
public interface IAuditActorContext
{
    /// <summary>Snapshot of the current actor.</summary>
    AuditActorSnapshot Current { get; }
}
