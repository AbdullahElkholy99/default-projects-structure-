namespace MedRepTracking.Core.Features.Roles.Commands.CreateRole;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator(IStringLocalizer<SharedResources> localizer, IRoleRepository roles)
    {
        RuleFor(command => command.Name)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty])
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100])
            .MustAsync(async (name, cancellationToken) => !await roles.ExistsByNameAsync(name, cancellationToken))
                .WithMessage(localizer[SharedResourcesKeys.IsExist]);

        RuleFor(command => command.Description)
            .MaximumLength(500).WithMessage(localizer[SharedResourcesKeys.MaxLengthis500]);
    }
}