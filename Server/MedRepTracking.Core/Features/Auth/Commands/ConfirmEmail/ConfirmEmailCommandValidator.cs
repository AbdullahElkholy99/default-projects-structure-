namespace MedRepTracking.Core.Features.Auth.Commands.ConfirmEmail;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Token)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
    }
}