namespace MedRepTracking.Core.Services;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Entities.Audit;

/// <inheritdoc />
public sealed class UserSessionService : IUserSessionService
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IAuditEventWriter _auditEventWriter;
    private readonly IAuditRequestContext _requestContext;
    private readonly ICurrentUser _currentUser;

    public UserSessionService(
        IRefreshTokenRepository refreshTokens,
        IDateTimeProvider dateTimeProvider,
        IAuditEventWriter auditEventWriter,
        IAuditRequestContext requestContext,
        ICurrentUser currentUser)
    {
        _refreshTokens = refreshTokens;
        _dateTimeProvider = dateTimeProvider;
        _auditEventWriter = auditEventWriter;
        _requestContext = requestContext;
        _currentUser = currentUser;
    }

    public async Task<int> RevokeAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var activeTokens = await _refreshTokens.GetActiveByUserAsync(userId, cancellationToken);
        if (activeTokens.Count == 0)
        {
            return 0;
        }

        var revokedAt = _dateTimeProvider.UtcNow;
        foreach (var token in activeTokens)
        {
            token.Revoke(revokedAt);
            _refreshTokens.Update(token);
        }

        var actorUserId = _currentUser.UserId;
        var request = _requestContext.Current;
        var auditEvent = AuditEventEnvelope.Create(
            AuditEventTypes.Authentication.SessionRevoked,
            SessionRevokedAuditPayload.Create(activeTokens.Count),
            actorUserId.HasValue ? AuditActorType.User : AuditActorType.System,
            actorUserId,
            entityType: "User",
            entityId: userId.ToString(),
            occurredAtUtc: revokedAt,
            correlationId: request.CorrelationId,
            request: request);

        await _auditEventWriter.WriteAsync(auditEvent, cancellationToken);

        return activeTokens.Count;
    }
}
