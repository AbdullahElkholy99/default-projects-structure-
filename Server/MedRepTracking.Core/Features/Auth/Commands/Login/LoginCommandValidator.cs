namespace MedRepTracking.Core.Features.Auth.Commands.Login;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .EmailAddress().WithMessage(localizer["InvalidEmail"]);

        RuleFor(command => command.Password)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);

        // TOTP codes are 6 digits; the handler strips spaces/dashes before verifying.
        RuleFor(command => command.TwoFactorCode)
            .Matches("^\\d{6}$").WithMessage(localizer[SharedResourcesKeys.InvaildCode])
            .When(command => !string.IsNullOrWhiteSpace(command.TwoFactorCode));
    }
}
