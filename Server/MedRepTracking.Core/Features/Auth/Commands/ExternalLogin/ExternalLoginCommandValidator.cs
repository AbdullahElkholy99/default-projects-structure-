namespace MedRepTracking.Core.Features.Auth.Commands.ExternalLogin;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class ExternalLoginCommandValidator : AbstractValidator<ExternalLoginCommand>
{
    public ExternalLoginCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Provider)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);

        RuleFor(command => command.IdToken)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
    }
}