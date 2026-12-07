namespace MedRepTracking.Core.Features.Users.Commands.UpdateProfile;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.FirstName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);

        RuleFor(command => command.LastName)
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);
    }
}