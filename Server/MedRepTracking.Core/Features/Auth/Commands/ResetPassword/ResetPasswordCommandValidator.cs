namespace MedRepTracking.Core.Features.Auth.Commands.ResetPassword;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Token)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);

        RuleFor(command => command.NewPassword)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .MinimumLength(8).WithMessage(localizer[SharedResourcesKeys.PasswordMinLength]);

        RuleFor(command => command.ConfirmPassword)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .Equal(command => command.NewPassword).WithMessage(localizer[SharedResourcesKeys.PasswordNotEqualConfirmPass]);
    }
}