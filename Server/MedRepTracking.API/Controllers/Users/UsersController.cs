namespace MedRepTracking.API.Controllers.Users;

using MediatR;
using MedRepTracking.API.Controllers;
using MedRepTracking.Core.Features.Users.Commands.ActivateUser;
using MedRepTracking.Core.Features.Users.Commands.AssignPermissionsToUser;
using MedRepTracking.Core.Features.Users.Commands.AssignRolesToUser;
using MedRepTracking.Core.Features.Users.Commands.CreateUser;
using MedRepTracking.Core.Features.Users.Commands.DeactivateUser;
using MedRepTracking.Core.Features.Users.Commands.DeleteUser;
using MedRepTracking.Core.Features.Users.Commands.LockUser;
using MedRepTracking.Core.Features.Users.Commands.ResetUserPassword;
using MedRepTracking.Core.Features.Users.Commands.UnlockUser;
using MedRepTracking.Core.Features.Users.Commands.UpdateUser;
using MedRepTracking.Core.Features.Users.Queries.GetUserById;
using MedRepTracking.Core.Features.Users.Queries.GetUsers;
using MedRepTracking.Core.Result;
using Microsoft.AspNetCore.Mvc;

[Route("api/users")]
public sealed class UsersController : AppControllerBase
{
    /// <summary>Paged user list. Query params: <c>pageNumber</c>, <c>pageSize</c>, <c>search</c>, <c>status</c>. Requires <c>Users.Read</c>.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetUsersQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }


    /// <summary>Gets the full record of one user (roles + direct permission overrides). Requires <c>Users.Read</c>.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Creates a user account (optional roles at creation). Requires <c>Users.Create</c>.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateUserCommand(
            request.UserName,
            request.Email,
            request.Password,
            request.ConfirmPassword,
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.RoleIds ?? []);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Updates a user's profile fields. Requires <c>Users.Update</c>.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateUserCommand(id, request.FirstName, request.LastName, request.PhoneNumber), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Soft-deletes a user account. Requires <c>Users.Delete</c>.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Activates a user account. Requires <c>Users.Activate</c>.</summary>
    [HttpPut("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ActivateUserCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Deactivates a user account. Requires <c>Users.Activate</c>.</summary>
    [HttpPut("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeactivateUserCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Locks an account; <c>lockoutMinutes</c> 0 or omitted means indefinitely. Requires <c>Users.Lock</c>.</summary>
    [HttpPut("{id:guid}/lock")]
    public async Task<IActionResult> Lock(Guid id, [FromBody] LockUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new LockUserCommand(id, request.LockoutMinutes), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Unlocks an account and invalidates its live sessions. Requires <c>Users.Lock</c>.</summary>
    [HttpPut("{id:guid}/unlock")]
    public async Task<IActionResult> Unlock(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UnlockUserCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Administratively resets a user's password. Requires <c>Users.ResetPassword</c>.</summary>
    [HttpPut("{id:guid}/password-reset")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetUserPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ResetUserPasswordCommand(id, request.NewPassword, request.ConfirmPassword), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Sets the exact role set of a user. Requires <c>Users.ManageRoles</c>.</summary>
    [HttpPut("{id:guid}/roles")]
    public async Task<IActionResult> AssignRoles(Guid id, [FromBody] AssignRolesToUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new AssignRolesToUserCommand(id, request.RoleIds), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Sets the exact direct permission overrides (Allow/Deny) of a user. Requires <c>Permissions.Manage</c>.</summary>
    [HttpPut("{id:guid}/permissions")]
    public async Task<IActionResult> AssignPermissions(Guid id, [FromBody] AssignPermissionsToUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new AssignPermissionsToUserCommand(id, request.Assignments), cancellationToken);
        return result.ToActionResult();
    }
}

public sealed record CreateUserRequest(
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,
    string? FirstName,
    string? LastName,
    string? PhoneNumber,
    IReadOnlyList<Guid>? RoleIds);

public sealed record UpdateUserRequest(string? FirstName, string? LastName, string? PhoneNumber);

public sealed record LockUserRequest(int LockoutMinutes = 0);

public sealed record ResetUserPasswordRequest(string NewPassword, string ConfirmPassword);

public sealed record AssignRolesToUserRequest(IReadOnlyList<Guid> RoleIds);

public sealed record AssignPermissionsToUserRequest(IReadOnlyList<DirectPermissionAssignment> Assignments);


