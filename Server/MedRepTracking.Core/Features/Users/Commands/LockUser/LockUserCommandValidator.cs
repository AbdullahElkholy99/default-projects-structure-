namespace MedRepTracking.Core.Features.Users.Commands.LockUser;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class LockUserCommandValidator : AbstractValidator<LockUserCommand>
{
    public LockUserCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);

        // 0 means "lock indefinitely"; anything negative is rejected.
        RuleFor(command => command.LockoutMinutes)
            .GreaterThanOrEqualTo(0).WithMessage(localizer[SharedResourcesKeys.BadRequest]);
    }
}