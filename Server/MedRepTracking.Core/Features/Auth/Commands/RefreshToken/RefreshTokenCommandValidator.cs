namespace MedRepTracking.Core.Features.Auth.Commands.RefreshToken;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.RefreshToken)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
    }
}