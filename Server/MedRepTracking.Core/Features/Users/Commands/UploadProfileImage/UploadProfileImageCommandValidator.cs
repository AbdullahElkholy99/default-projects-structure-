namespace MedRepTracking.Core.Features.Users.Commands.UploadProfileImage;

using MedRepTracking.Core.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

/// <summary>Validates an uploaded profile image before any storage work is performed.</summary>
public sealed class UploadProfileImageCommandValidator : AbstractValidator<UploadProfileImageCommand>
{
    /// <summary>Largest accepted image, 5 MiB.</summary>
    public const long MaxFileSize = 5L * 1024 * 1024;

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/jpg",
        "image/png",
        "image/webp",
    };

    private static readonly char[] PathSeparators = ['/', '\\'];

    public UploadProfileImageCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(command => command.File)
            .NotNull().WithMessage(localizer[SharedResourcesKeys.NoImage]);

        RuleFor(command => command.File!.Content)
            .NotNull().WithMessage(localizer[SharedResourcesKeys.NoImage])
            .When(command => command.File is not null);

        RuleFor(command => command.File!.Length)
            .GreaterThan(0).WithMessage(localizer[SharedResourcesKeys.NoImage])
            .LessThanOrEqualTo(MaxFileSize).WithMessage(localizer[SharedResourcesKeys.FailedToUploadImage])
            .When(command => command.File is not null);

        RuleFor(command => command.File!.ContentType)
            .Must(IsAllowedContentType).WithMessage(localizer[SharedResourcesKeys.FailedToUploadImage])
            .When(command => command.File is not null);

        RuleFor(command => command.File!.FileName)
            .Must(IsSafeFileName).WithMessage(localizer[SharedResourcesKeys.FailedToUploadImage])
            .When(command => command.File is not null);
    }

    private static bool IsAllowedContentType(string? contentType) =>
        contentType is not null && AllowedContentTypes.Contains(contentType.Trim());

    private static bool IsSafeFileName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            // The original name is never used for storage; an absent name is harmless.
            return true;
        }

        return !Path.IsPathRooted(fileName)
            && !fileName.Contains("..", StringComparison.Ordinal)
            && fileName.IndexOfAny(PathSeparators) < 0
            && fileName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
    }
}
