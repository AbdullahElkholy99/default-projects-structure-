namespace MedRepTracking.Core.Features.Users.Commands.AssignPermissionsToUser;

using MedRepTracking.Core.Resources;
using MedRepTracking.Entities.Enums;
using FluentValidation;
using Microsoft.Extensions.Localization;

public sealed class AssignPermissionsToUserCommandValidator : AbstractValidator<AssignPermissionsToUserCommand>
{
    public AssignPermissionsToUserCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.UserId)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.UserIsNotFound]);

        RuleFor(command => command.Assignments)
            .NotNull().WithMessage(localizer[SharedResourcesKeys.PermissionNotExist]);

        RuleForEach(command => command.Assignments)
            .ChildRules(assignment =>
            {
                assignment.RuleFor(item => item.PermissionId)
                    .NotEmpty().WithMessage(localizer[SharedResourcesKeys.PermissionNotExist]);
                assignment.RuleFor(item => item.Access)
                    .IsInEnum().WithMessage(localizer[SharedResourcesKeys.BadRequest]);
            })
            .When(command => command.Assignments is not null);

        RuleFor(command => command.Assignments)
            .Must(assignments => assignments
                .Select(assignment => assignment.PermissionId)
                .Distinct()
                .Count() == assignments.Count)
                .WithMessage(localizer[SharedResourcesKeys.DuplicatePermissions])
            .When(command => command.Assignments is not null);
    }
}