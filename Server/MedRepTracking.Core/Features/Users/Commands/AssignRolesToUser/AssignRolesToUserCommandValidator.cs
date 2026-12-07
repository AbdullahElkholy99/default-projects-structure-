namespace MedRepTracking.Core.Features.Users.Commands.AssignRolesToUser;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class AssignRolesToUserCommandValidator : AbstractValidator<AssignRolesToUserCommand>
{
    public AssignRolesToUserCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.UserId)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);

        RuleFor(command => command.RoleIds)
            .NotNull()
                .WithMessage(localizer[SharedResourcesKeys.ExactlyOneRole]);

        RuleFor(command => command.RoleIds)
            .Must(roleIds => roleIds.Count == 1)
                .WithMessage(localizer[SharedResourcesKeys.ExactlyOneRole])
            .When(command => command.RoleIds is not null);
    }
}