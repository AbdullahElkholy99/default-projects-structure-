namespace MedRepTracking.Core.Features.Auth.Commands.RefreshToken;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Core.Features.Auth.Services;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Audit;
using MedRepTracking.Entities.Enums;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<LoginResult>>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUserRepository _users;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ITokenIssuer _tokenIssuer;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUser _currentUser;
    private readonly IUserSessionService _sessions;
    private readonly IAuditEventWriter _auditEventWriter;
    private readonly IAuditRequestContext _requestContext;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokens,
        IUserRepository users,
        IJwtTokenService jwtTokenService,
        ITokenIssuer tokenIssuer,
        IDateTimeProvider dateTimeProvider,
        ICurrentUser currentUser,
        IUserSessionService sessions,
        IAuditEventWriter auditEventWriter,
        IAuditRequestContext requestContext,
        IStringLocalizer<SharedResources> localizer)
    {
        _refreshTokens = refreshTokens;
        _users = users;
        _jwtTokenService = jwtTokenService;
        _tokenIssuer = tokenIssuer;
        _dateTimeProvider = dateTimeProvider;
        _currentUser = currentUser;
        _sessions = sessions;
        _auditEventWriter = auditEventWriter;
        _requestContext = requestContext;
        _localizer = localizer;
    }

    public async Task<Result<LoginResult>> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var tokenHash = _jwtTokenService.HashToken(command.RefreshToken);

        var storedToken = await _refreshTokens.GetByHashAsync(tokenHash, cancellationToken);
        if (storedToken is null)
        {
            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.InvalidRefreshToken", _localizer[SharedResourcesKeys.InvalidCredentials]));
        }

        if (storedToken.RevokedAt is not null)
        {
            // Reuse of an already-revoked token is treated as theft: revoke the whole family.
            var activeTokens = await _refreshTokens.GetActiveByUserAsync(storedToken.UserId, cancellationToken);
            foreach (var activeToken in activeTokens)
            {
                activeToken.Revoke(_dateTimeProvider.UtcNow);
                _refreshTokens.Update(activeToken);
            }

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.InvalidRefreshToken", _localizer[SharedResourcesKeys.InvalidCredentials]));
        }

        if (storedToken.IsExpiredAt(_dateTimeProvider.UtcNow))
        {
            storedToken.Revoke(_dateTimeProvider.UtcNow);
            _refreshTokens.Update(storedToken);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.RefreshTokenExpired", _localizer[SharedResourcesKeys.InvalidCredentials]));
        }

        var user = await _users.GetByIdAsync(storedToken.UserId, cancellationToken);
        var now = _dateTimeProvider.UtcNow;
        var isLockedOut = user is not null
            && (user.Status == UserStatus.Locked
                || (user.LockoutEnd.HasValue && user.LockoutEnd.Value > now));

        if (user is null || user.Id != storedToken.UserId || user.IsDeleted || user.IsInactive() || isLockedOut)
        {
            // A rejected account state terminates every session for that user. The session
            // service is the single revocation path used by all security-state transitions.
            await _sessions.RevokeAllAsync(storedToken.UserId, cancellationToken);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.InvalidRefreshToken", _localizer[SharedResourcesKeys.InvalidCredentials]));
        }

        var tokens = await _tokenIssuer.RotateRefreshTokenAsync(
            user,
            storedToken,
            _currentUser.IpAddress,
            command.Device,
            cancellationToken);

        var request = _requestContext.Current;
        var auditEvent = AuditEventEnvelope.Create(
            AuditEventTypes.Authentication.TokenRefreshed,
            TokenRefreshedAuditPayload.Create(),
            AuditActorType.User,
            actorUserId: user.Id,
            entityType: "User",
            entityId: user.Id.ToString(),
            occurredAtUtc: _dateTimeProvider.UtcNow,
            correlationId: request.CorrelationId,
            request: request);

        await _auditEventWriter.WriteAsync(auditEvent, cancellationToken);

        return Result.Success(new LoginResult(RequiresTwoFactor: false, Tokens: tokens));
    }
}
