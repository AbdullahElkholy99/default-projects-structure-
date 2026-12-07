namespace MedRepTracking.Core.Features.Auth.Commands.DisableTwoFactor;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Audit;
using MedRepTracking.Entities.Models.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

public sealed class DisableTwoFactorCommandHandler : IRequestHandler<DisableTwoFactorCommand, Result>
{
    private const string TotpProof = "PasswordAndTotp";
    private const string RecoveryProof = "PasswordAndRecoveryCode";

    private readonly IUserRepository _users;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUser _currentUser;
    private readonly ITotpService _totpService;
    private readonly IMfaEnrollmentService _enrollments;
    private readonly IRecoveryCodeService _recoveryCodes;
    private readonly IUserSessionService _sessions;
    private readonly IAuditEventWriter _auditEventWriter;
    private readonly IAuditRequestContext _requestContext;
    private readonly IDateTimeProvider _clock;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public DisableTwoFactorCommandHandler(
        IUserRepository users,
        UserManager<ApplicationUser> userManager,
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
        _userManager = userManager;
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

    public async Task<Result> Handle(DisableTwoFactorCommand command, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return InvalidProof();
        }

        var userId = _currentUser.UserId.Value;
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return InvalidProof();
        }

        // Already-disabled accounts are idempotent no-ops. There is no second factor left to
        // protect and no state, stamp or session should change.
        if (!user.TwoFactorEnabled)
        {
            return Result.Success();
        }

        var hasValidPassword = await _userManager.CheckPasswordAsync(user, command.Password ?? string.Empty);
        if (!hasValidPassword)
        {
            return InvalidProof();
        }

        var proofMethod = await ResolveProofAsync(user, command, cancellationToken);
        if (proofMethod is null)
        {
            return InvalidProof();
        }

        user.DisableTwoFactor();
        _users.Update(user);

        await _enrollments.InvalidateAsync(user.Id, cancellationToken);
        await _recoveryCodes.InvalidateAllAsync(user.Id, cancellationToken);
        await _users.UpdateSecurityStampAsync(user, cancellationToken);

        var revokedSessions = await _sessions.RevokeAllAsync(user.Id, cancellationToken);

        var request = _requestContext.Current;
        var auditEvent = AuditEventEnvelope.Create(
            AuditEventTypes.Authentication.MfaDisabled,
            MfaDisabledAuditPayload.Create(proofMethod, revokedSessions),
            AuditActorType.User,
            actorUserId: userId,
            entityType: "User",
            entityId: userId.ToString(),
            occurredAtUtc: _clock.UtcNow,
            correlationId: request.CorrelationId,
            request: request);

        await _auditEventWriter.WriteAsync(auditEvent, cancellationToken);

        return Result.Success();
    }

    private async Task<string?> ResolveProofAsync(
        ApplicationUser user,
        DisableTwoFactorCommand command,
        CancellationToken cancellationToken)
    {
        var code = (command.Code ?? string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);
        if (code.Length > 0
            && !string.IsNullOrEmpty(user.TwoFactorSecret)
            && _totpService.ValidateCode(user.TwoFactorSecret, code))
        {
            return TotpProof;
        }

        var recoveryCode = (command.RecoveryCode ?? string.Empty).Trim();
        if (recoveryCode.Length > 0
            && await _recoveryCodes.TryRedeemAsync(user.Id, recoveryCode, cancellationToken))
        {
            return RecoveryProof;
        }

        return null;
    }

    private Result InvalidProof() =>
        Result.Failure(Error.Unauthorized(
            "Auth.InvalidMfaProof",
            _localizer[SharedResourcesKeys.InvalidCredentials]));
}
