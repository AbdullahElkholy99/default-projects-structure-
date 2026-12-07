namespace MedRepTracking.API.Controllers.Account;

using MedRepTracking.API.Common;
using MedRepTracking.API.Controllers;
using MedRepTracking.Core.Features.Roles.Commands.AssignPermissionsToRole;
using MedRepTracking.Core.Features.Roles.Commands.CreateRole;
using MedRepTracking.Core.Features.Roles.Commands.DeleteRole;
using MedRepTracking.Core.Features.Roles.Commands.UpdateRole;
using MedRepTracking.Core.Features.Roles.Queries.GetRoleById;
using MedRepTracking.Core.Features.Roles.Queries.GetRoles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Authorize]
[Route("api/roles")]
public sealed class RolesController : AppControllerBase
{
    /// <summary>Lists every role with its permission set. Requires <c>Roles.Read</c>.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRolesQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Gets one role with its permission ids and names. Requires <c>Roles.Read</c>.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRoleByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Creates a role. Requires <c>Roles.Create</c>.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateRoleCommand(request.Name, request.Description), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Updates role metadata (name is immutable). Requires <c>Roles.Update</c>.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateRoleCommand(id, request.Description), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Soft-deletes a role. System roles and roles assigned to users are refused. Requires <c>Roles.Delete</c>.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteRoleCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Sets the exact permission set of a role (grants new, revokes extras). Requires <c>Roles.AssignPermissions</c>.</summary>
    [HttpPut("{id:guid}/permissions")]
    public async Task<IActionResult> AssignPermissions(Guid id, [FromBody] AssignRolePermissionsRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new AssignPermissionsToRoleCommand(id, request.PermissionIds), cancellationToken);
        return result.ToActionResult();
    }
}

public sealed record CreateRoleRequest(string Name, string? Description);

public sealed record UpdateRoleRequest(string? Description);

public sealed record AssignRolePermissionsRequest(IReadOnlyList<Guid> PermissionIds);