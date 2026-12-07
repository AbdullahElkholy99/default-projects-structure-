namespace MedRepTracking.Core.Features.Users.Commands.UnlockUser;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class UnlockUserCommandValidator : AbstractValidator<UnlockUserCommand>
{
    public UnlockUserCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);
    }
}