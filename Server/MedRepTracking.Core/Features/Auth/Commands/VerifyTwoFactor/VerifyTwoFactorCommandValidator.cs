namespace MedRepTracking.Core.Features.Auth.Commands.VerifyTwoFactor;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class VerifyTwoFactorCommandValidator : AbstractValidator<VerifyTwoFactorCommand>
{
    public VerifyTwoFactorCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Code)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .Matches("^\\d{6}$").WithMessage(localizer[SharedResourcesKeys.InvaildCode]);
    }
}
