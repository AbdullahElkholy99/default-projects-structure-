namespace MedRepTracking.Core.Features.Users.Commands.UpdateUser;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);

        RuleFor(command => command.FirstName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);

        RuleFor(command => command.LastName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);
    }
}