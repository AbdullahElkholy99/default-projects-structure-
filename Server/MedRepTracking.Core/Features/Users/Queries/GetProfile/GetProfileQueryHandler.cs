namespace MedRepTracking.Core.Features.Users.Queries.GetProfile;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Features.Auth.Services;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, Result<CurrentUserProfileResponse>>
{
    private readonly IUserRepository _users;
    private readonly ITokenIssuer _tokenIssuer;
    private readonly ICurrentUser _currentUser;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public GetProfileQueryHandler(
        IUserRepository users,
        ITokenIssuer tokenIssuer,
        ICurrentUser currentUser,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _tokenIssuer = tokenIssuer;
        _currentUser = currentUser;
        _localizer = localizer;
    }

    public async Task<Result<CurrentUserProfileResponse>> Handle(GetProfileQuery query, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<CurrentUserProfileResponse>(Error.NotFound(
                "UserIsNotFound",
                _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var view = await _tokenIssuer.BuildUserViewAsync(user, cancellationToken);

        return Result.Success(new CurrentUserProfileResponse(
            view.Id,
            view.UserName,
            view.Email,
            view.FirstName,
            view.LastName,
            user.PhoneNumber,
            user.EmailConfirmed,
            user.TwoFactorEnabled,
            view.Roles,
            view.Permissions,
            user.ProfileImageUrl));
    }
}