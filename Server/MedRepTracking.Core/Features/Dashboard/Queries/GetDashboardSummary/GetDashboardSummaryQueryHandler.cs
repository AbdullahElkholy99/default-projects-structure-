namespace MedRepTracking.Core.Features.Dashboard.Queries.GetDashboardSummary;

using MediatR;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Result;

public sealed class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, Result<AdminDashboardSummary>>
{
    private readonly IAdminDashboardReadService _dashboard;

    public GetDashboardSummaryQueryHandler(IAdminDashboardReadService dashboard)
    {
        _dashboard = dashboard;
    }

    public async Task<Result<AdminDashboardSummary>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var summary = await _dashboard.GetSummaryAsync(cancellationToken);
        return Result.Success(summary);
    }
}
