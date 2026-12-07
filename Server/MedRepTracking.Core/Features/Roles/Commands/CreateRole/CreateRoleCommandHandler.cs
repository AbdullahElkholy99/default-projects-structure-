namespace MedRepTracking.Core.Features.Roles.Commands.CreateRole;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using MedRepTracking.Entities.Models.Roles;
using Microsoft.Extensions.Localization;

public sealed class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<Guid>>
{
    private readonly IRoleRepository _roles;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public CreateRoleCommandHandler(IRoleRepository roles, IStringLocalizer<SharedResources> localizer)
    {
        _roles = roles;
        _localizer = localizer;
    }

    public async Task<Result<Guid>> Handle(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        if (await _roles.ExistsByNameAsync(command.Name, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Conflict(
                "RoleAlreadyExists",
                _localizer[SharedResourcesKeys.RoleAlreadyExists]));
        }

        var role = new ApplicationRole(command.Name, command.Description);

        await _roles.AddAsync(role, cancellationToken);

        return Result.Success(role.Id);
    }
}
