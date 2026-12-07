namespace MedRepTracking.Core.Features.Auth.Commands.RevokeToken;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class RevokeTokenCommandValidator : AbstractValidator<RevokeTokenCommand>
{
    public RevokeTokenCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.RefreshToken)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
    }
}