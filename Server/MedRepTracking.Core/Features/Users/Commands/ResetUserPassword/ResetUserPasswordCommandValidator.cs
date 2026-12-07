namespace MedRepTracking.Core.Features.Users.Commands.ResetUserPassword;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class ResetUserPasswordCommandValidator : AbstractValidator<ResetUserPasswordCommand>
{
    public ResetUserPasswordCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);

        RuleFor(command => command.NewPassword)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty])
            .MinimumLength(8).WithMessage(localizer[SharedResourcesKeys.PasswordMinLength])
            .Equal(command => command.ConfirmPassword).WithMessage(localizer[SharedResourcesKeys.PasswordNotEqualConfirmPass]);

        RuleFor(command => command.ConfirmPassword)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
    }
}