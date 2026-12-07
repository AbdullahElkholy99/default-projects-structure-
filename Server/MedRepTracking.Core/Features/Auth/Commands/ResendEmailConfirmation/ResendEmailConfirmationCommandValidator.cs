namespace MedRepTracking.Core.Features.Auth.Commands.ResendEmailConfirmation;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class ResendEmailConfirmationCommandValidator : AbstractValidator<ResendEmailConfirmationCommand>
{
    public ResendEmailConfirmationCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .EmailAddress().WithMessage(localizer[SharedResourcesKeys.InvalidEmail]);
    }
}