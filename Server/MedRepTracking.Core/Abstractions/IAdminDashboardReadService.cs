namespace MedRepTracking.Core.Abstractions;

public interface IAdminDashboardReadService
{
    Task<AdminDashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default);
}

public sealed record AdminDashboardSummary(
    int TotalUsers,
    int ActiveUsers,
    int InactiveUsers,
    int TotalRoles,
    int TotalPermissions);
