namespace MedRepTracking.Core.Abstractions;

using MedRepTracking.Entities.Audit;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLogEntry entry, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AuditLogEntry>> GetRecentAsync(int take, CancellationToken cancellationToken = default);
}