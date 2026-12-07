namespace MedRepTracking.Core.Features.Dashboard.Queries.GetDashboardSummary;

using MediatR;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Result;

[Authorize(Roles = "Admin|SuperAdmin")]
public sealed record GetDashboardSummaryQuery : IRequest<Result<AdminDashboardSummary>>;
