namespace MedRepTracking.API.Controllers.Dashboard;

using MedRepTracking.API.Controllers;
using MedRepTracking.Core.Features.Dashboard.Queries.GetDashboardSummary;
using MedRepTracking.Core.Result;
using Microsoft.AspNetCore.Mvc;

[Route("api/dashboard")]
public sealed class DashboardController : AppControllerBase
{
    /// <summary>Returns a generic admin dashboard summary.</summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetDashboardSummaryQuery(), cancellationToken);
        return result.ToActionResult();
    }
}
