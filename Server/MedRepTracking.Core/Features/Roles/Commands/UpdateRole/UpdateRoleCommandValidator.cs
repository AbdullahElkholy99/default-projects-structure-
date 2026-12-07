namespace MedRepTracking.Core.Features.Roles.Commands.UpdateRole;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.RoleNotExist]);

        RuleFor(command => command.Description)
            .MaximumLength(500).WithMessage(localizer[SharedResourcesKeys.MaxLengthis500]);
    }
}