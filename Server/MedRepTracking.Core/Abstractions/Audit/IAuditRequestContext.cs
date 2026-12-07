namespace MedRepTracking.Core.Abstractions.Audit;

using MedRepTracking.Entities.Audit;

public interface IAuditRequestContext
{
    AuditRequestSnapshot Current { get; }
}
