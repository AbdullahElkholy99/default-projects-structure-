namespace MedRepTracking.Infrastructure.Services;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public sealed class AdminDashboardReadService : IAdminDashboardReadService
{
    private readonly AppDbContext _db;

    public AdminDashboardReadService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await _db.Users.IgnoreQueryFilters().CountAsync(u => !u.IsDeleted, cancellationToken);
        var activeUsers = await _db.Users.IgnoreQueryFilters().CountAsync(u => !u.IsDeleted && u.Status == MedRepTracking.Entities.Enums.UserStatus.Active, cancellationToken);
        var inactiveUsers = totalUsers - activeUsers;
        var totalRoles = await _db.Roles.CountAsync(cancellationToken);
        var totalPermissions = await _db.Permissions.CountAsync(cancellationToken);

        return new AdminDashboardSummary(totalUsers, activeUsers, inactiveUsers, totalRoles, totalPermissions);
    }
}

