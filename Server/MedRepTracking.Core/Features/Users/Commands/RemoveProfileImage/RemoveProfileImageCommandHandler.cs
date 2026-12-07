namespace MedRepTracking.Core.Features.Users.Commands.RemoveProfileImage;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

public sealed class RemoveProfileImageCommandHandler : IRequestHandler<RemoveProfileImageCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly IFileStorage _storage;
    private readonly IStringLocalizer<SharedResources> _localizer;
    private readonly ILogger<RemoveProfileImageCommandHandler> _logger;

    public RemoveProfileImageCommandHandler(
        IUserRepository users,
        ICurrentUser currentUser,
        IFileStorage storage,
        IStringLocalizer<SharedResources> localizer,
        ILogger<RemoveProfileImageCommandHandler> logger)
    {
        _users = users;
        _currentUser = currentUser;
        _storage = storage;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<Result> Handle(RemoveProfileImageCommand command, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound(
                "UserIsNotFound",
                _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var previousImage = user.ProfileImageUrl;
        user.SetProfileImageUrl(null);
        _users.Update(user);

        if (!string.IsNullOrWhiteSpace(previousImage))
        {
            try
            {
                await _storage.DeleteAsync(previousImage, cancellationToken);
            }
            catch (Exception exception)
            {
                // Clearing the database field has already succeeded; cleanup is best-effort.
                _logger.LogWarning(exception, "Could not delete profile image {Path} for user {UserId}", previousImage, userId);
            }
        }

        return Result.Success();
    }
}
