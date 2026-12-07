namespace MedRepTracking.Core.Features.Auth.Commands.RevokeToken;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Audit;
using MediatR;

public sealed class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, Result>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IAuditEventWriter _auditEventWriter;
    private readonly IAuditRequestContext _requestContext;

    public RevokeTokenCommandHandler(
        IRefreshTokenRepository refreshTokens,
        IJwtTokenService jwtTokenService,
        IDateTimeProvider dateTimeProvider,
        IAuditEventWriter auditEventWriter,
        IAuditRequestContext requestContext)
    {
        _refreshTokens = refreshTokens;
        _jwtTokenService = jwtTokenService;
        _dateTimeProvider = dateTimeProvider;
        _auditEventWriter = auditEventWriter;
        _requestContext = requestContext;
    }

    public async Task<Result> Handle(RevokeTokenCommand command, CancellationToken cancellationToken)
    {
        var token = await _refreshTokens.GetByHashAsync(
            _jwtTokenService.HashToken(command.RefreshToken),
            cancellationToken);

        if (token is not null)
        {
            var revokedAt = _dateTimeProvider.UtcNow;
            token.Revoke(revokedAt);
            _refreshTokens.Update(token);

            // Only a real server-side revocation is reported as sign-out. An unknown token
            // still returns the existing idempotent success response but produces no event.
            var request = _requestContext.Current;
            var auditEvent = AuditEventEnvelope.Create(
                AuditEventTypes.Authentication.Logout,
                LogoutAuditPayload.Create(),
                AuditActorType.User,
                actorUserId: token.UserId,
                entityType: "User",
                entityId: token.UserId.ToString(),
                occurredAtUtc: revokedAt,
                correlationId: request.CorrelationId,
                request: request);

            await _auditEventWriter.WriteAsync(auditEvent, cancellationToken);
        }

        return Result.Success();
    }
}
