namespace MedRepTracking.Core.Features.Users.Commands.DeactivateUser;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);
    }
}