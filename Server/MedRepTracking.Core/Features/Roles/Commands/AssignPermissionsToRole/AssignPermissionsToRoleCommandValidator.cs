namespace MedRepTracking.Core.Features.Roles.Commands.AssignPermissionsToRole;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class AssignPermissionsToRoleCommandValidator : AbstractValidator<AssignPermissionsToRoleCommand>
{
    public AssignPermissionsToRoleCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.RoleId)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.RoleNotExist]);

        // An empty list is legal: it clears every permission from the role.
        RuleFor(command => command.PermissionIds)
            .NotNull().WithMessage(localizer[SharedResourcesKeys.PermissionNotExist]);

        RuleFor(command => command.PermissionIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
                .WithMessage(localizer[SharedResourcesKeys.DuplicatePermissions])
            .When(command => command.PermissionIds is not null);
    }
}