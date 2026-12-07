namespace MedRepTracking.Core.Features.Users.Commands.CreateUser;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator(IStringLocalizer<SharedResources> localizer, IUserRepository users)
    {
        RuleFor(command => command.UserName)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty])
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100])
            .MustAsync(async (userName, cancellationToken) => !await users.ExistsByUserNameAsync(userName, cancellationToken))
                .WithMessage(localizer[SharedResourcesKeys.UserNameIsExist]);

        RuleFor(command => command.Email)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty])
            .EmailAddress().WithMessage(localizer[SharedResourcesKeys.InvalidEmail])
            .MustAsync(async (email, cancellationToken) => !await users.ExistsByEmailAsync(email, cancellationToken))
                .WithMessage(localizer[SharedResourcesKeys.EmailIsExist]);

        RuleFor(command => command.Password)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty])
            .MinimumLength(8).WithMessage(localizer[SharedResourcesKeys.PasswordMinLength])
            .Equal(command => command.ConfirmPassword).WithMessage(localizer[SharedResourcesKeys.PasswordNotEqualConfirmPass]);

        RuleFor(command => command.ConfirmPassword)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);

        RuleFor(command => command.FirstName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);

        RuleFor(command => command.LastName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);

        RuleFor(command => command.RoleIds)
            .NotNull()
                .WithMessage(localizer[SharedResourcesKeys.ExactlyOneRole]);

        RuleFor(command => command.RoleIds)
            .Must(roleIds => roleIds.Count == 1)
                .WithMessage(localizer[SharedResourcesKeys.ExactlyOneRole])
            .When(command => command.RoleIds is not null);
    }
}