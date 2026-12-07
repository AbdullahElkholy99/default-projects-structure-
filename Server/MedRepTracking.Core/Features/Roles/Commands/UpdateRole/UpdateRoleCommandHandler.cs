namespace MedRepTracking.Core.Features.Roles.Commands.UpdateRole;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result>
{
    private readonly IRoleRepository _roles;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public UpdateRoleCommandHandler(IRoleRepository roles, IStringLocalizer<SharedResources> localizer)
    {
        _roles = roles;
        _localizer = localizer;
    }

    public async Task<Result> Handle(UpdateRoleCommand command, CancellationToken cancellationToken)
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
                "CannotModifySystemRole",
                _localizer[SharedResourcesKeys.CannotModifySystemRole]));
        }

        role.Description = command.Description;
        _roles.Update(role);

        return Result.Success();
    }
}
