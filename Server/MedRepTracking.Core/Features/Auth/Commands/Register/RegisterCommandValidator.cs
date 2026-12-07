namespace MedRepTracking.Core.Features.Auth.Commands.Register;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator(IStringLocalizer<SharedResources> localizer, IUserRepository users)
    {
        RuleFor(command => command.UserName)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100])
            .MustAsync((userName, cancellationToken) => users.ExistsByUserNameAsync(userName, cancellationToken).ContinueWith(task => !task.Result))
            .WithMessage(localizer[SharedResourcesKeys.UserNameIsExist]);

        RuleFor(command => command.Email)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .EmailAddress().WithMessage(localizer["InvalidEmail"])
            .MustAsync((email, cancellationToken) => users.ExistsByEmailAsync(email, cancellationToken).ContinueWith(task => !task.Result))
            .WithMessage(localizer[SharedResourcesKeys.EmailIsExist]);

        RuleFor(command => command.Password)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .MinimumLength(8).WithMessage(localizer["PasswordMinLength"]);

        RuleFor(command => command.ConfirmPassword)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required])
            .Equal(command => command.Password).WithMessage(localizer[SharedResourcesKeys.PasswordNotEqualConfirmPass]);

        RuleFor(command => command.FirstName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);

        RuleFor(command => command.LastName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);
    }
}