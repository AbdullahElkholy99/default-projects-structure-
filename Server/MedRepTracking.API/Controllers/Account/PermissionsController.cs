namespace MedRepTracking.API.Controllers.Account;

using MedRepTracking.API.Common;
using MedRepTracking.API.Controllers;
using MedRepTracking.Core.Features.Permissions.Queries.GetPermissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Authorize]
[Route("api/permissions")]
public sealed class PermissionsController : AppControllerBase
{
    /// <summary>Lists the full permission catalog for building role/user permission checklists. Requires <c>Roles.Read</c>.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPermissionsQuery(), cancellationToken);
        return result.ToActionResult();
    }
}