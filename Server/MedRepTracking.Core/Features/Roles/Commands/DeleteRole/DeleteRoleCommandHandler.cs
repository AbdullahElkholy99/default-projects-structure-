namespace MedRepTracking.Core.Features.Roles.Commands.DeleteRole;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, Result>
{
    private readonly IRoleRepository _roles;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public DeleteRoleCommandHandler(IRoleRepository roles, IStringLocalizer<SharedResources> localizer)
    {
        _roles = roles;
        _localizer = localizer;
    }

    public async Task<Result> Handle(DeleteRoleCommand command, CancellationToken cancellationToken)
    {
        var role = await _roles.GetByIdAsync(command.Id, cancellationToken);
        if (role is null)
        {
            return Result.Failure(Error.NotFound(
                "RoleNotExist",
                _localizer[SharedResourcesKeys.RoleNotExist]));
        }

        if (role.IsSystem)
        {
            return Result.Failure(Error.Forbidden(
                "CannotDeleteSystemRole",
                _localizer[SharedResourcesKeys.CannotDeleteSystemRole]));
        }

        if (await _roles.IsInUseAsync(command.Id, cancellationToken))
        {
            return Result.Failure(Error.Conflict(
                "RoleIsUsed",
                _localizer[SharedResourcesKeys.RoleIsUsed]));
        }

        _roles.Remove(role);

        return Result.Success();
    }
}
