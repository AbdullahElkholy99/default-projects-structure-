namespace MedRepTracking.Core.Features.Users.Commands.ActivateUser;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class ActivateUserCommandValidator : AbstractValidator<ActivateUserCommand>
{
    public ActivateUserCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);
    }
}