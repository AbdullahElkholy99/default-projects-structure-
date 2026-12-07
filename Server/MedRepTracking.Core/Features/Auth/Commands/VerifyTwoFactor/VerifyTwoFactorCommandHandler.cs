namespace MedRepTracking.Core.Features.Auth.Commands.VerifyTwoFactor;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Audit;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class VerifyTwoFactorCommandHandler : IRequestHandler<VerifyTwoFactorCommand, Result<TwoFactorVerificationResult>>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly ITotpService _totpService;
    private readonly IMfaEnrollmentService _enrollments;
    private readonly IRecoveryCodeService _recoveryCodes;
    private readonly IUserSessionService _sessions;
    private readonly IAuditEventWriter _auditEventWriter;
    private readonly IAuditRequestContext _requestContext;
    private readonly IDateTimeProvider _clock;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public VerifyTwoFactorCommandHandler(
        IUserRepository users,
        ICurrentUser currentUser,
        ITotpService totpService,
        IMfaEnrollmentService enrollments,
        IRecoveryCodeService recoveryCodes,
        IUserSessionService sessions,
        IAuditEventWriter auditEventWriter,
        IAuditRequestContext requestContext,
        IDateTimeProvider clock,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _currentUser = currentUser;
        _totpService = totpService;
        _enrollments = enrollments;
        _recoveryCodes = recoveryCodes;
        _sessions = sessions;
        _auditEventWriter = auditEventWriter;
        _requestContext = requestContext;
        _clock = clock;
        _localizer = localizer;
    }

    public async Task<Result<TwoFactorVerificationResult>> Handle(
        VerifyTwoFactorCommand command,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<TwoFactorVerificationResult>(
                Error.Unauthorized("Auth.UserNotFound", _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        if (user.TwoFactorEnabled)
        {
            return Result.Failure<TwoFactorVerificationResult>(
                Error.Conflict("Auth.TwoFactorAlreadyEnabled", _localizer[SharedResourcesKeys.AlreadyExists]));
        }

        var code = command.Code.Replace(" ", string.Empty).Replace("-", string.Empty);
        var secret = await _enrollments.TryConsumeValidAsync(
            user.Id,
            candidate => _totpService.ValidateCode(candidate, code),
            cancellationToken);

        if (secret is null)
        {
            return Result.Failure<TwoFactorVerificationResult>(
                Error.Unauthorized("Auth.InvalidTwoFactorCode", _localizer[SharedResourcesKeys.InvaildCode]));
        }

        user.EnableTwoFactor(secret);
        _users.Update(user);

        var recoveryCodes = await _recoveryCodes.GenerateAsync(user.Id, cancellationToken);

        // Enabling a second factor changes the security posture of every existing session.
        await _users.UpdateSecurityStampAsync(user, cancellationToken);
        var revokedSessions = await _sessions.RevokeAllAsync(user.Id, cancellationToken);

        var request = _requestContext.Current;
        var occurredAtUtc = _clock.UtcNow;
        var auditEvent = AuditEventEnvelope.Create(
            AuditEventTypes.Authentication.MfaEnabled,
            MfaEnabledAuditPayload.Create(recoveryCodes.Count),
            AuditActorType.User,
            actorUserId: userId,
            entityType: "User",
            entityId: userId.ToString(),
            occurredAtUtc: occurredAtUtc,
            correlationId: request.CorrelationId,
            request: request);

        await _auditEventWriter.WriteAsync(auditEvent, cancellationToken);

        return Result.Success(new TwoFactorVerificationResult(recoveryCodes));
    }
}
