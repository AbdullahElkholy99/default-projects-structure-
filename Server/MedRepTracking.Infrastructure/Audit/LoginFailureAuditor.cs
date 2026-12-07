namespace MedRepTracking.Infrastructure.Audit;

using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Entities.Audit;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Boundary adapter for failed-login auditing. A failed command result is never committed by
/// <see cref="MedRepTracking.Core.Behaviors.TransactionBehavior"/>, so this service creates a short-lived scope
/// and uses the existing <see cref="IAuditEventWriter"/> and <see cref="MedRepTracking.Core.Abstractions.IUnitOfWork"/>
/// from that scope to persist exactly one audit row. The calling request's DbContext is never
/// saved, which prevents Identity's in-memory access-failed-count/lockout changes from being
/// committed as a side effect of auditing.
/// </summary>
public sealed class LoginFailureAuditor : ILoginFailureAuditor
{
    private readonly IServiceScopeFactory _scopeFactory;

    public LoginFailureAuditor(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    /// <inheritdoc />
    public async Task RecordAsync(
        AuthenticationFailureCategory category,
        CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;

        var request = services.GetRequiredService<IAuditRequestContext>().Current;
        var envelope = AuditEventEnvelope.Create(
            AuditEventTypes.Authentication.LoginFailed,
            LoginFailedAuditPayload.Create(category),
            AuditActorType.Anonymous,
            occurredAtUtc: request.RequestTimestampUtc,
            request: request);

        var writer = services.GetRequiredService<IAuditEventWriter>();
        var unitOfWork = services.GetRequiredService<MedRepTracking.Core.Abstractions.IUnitOfWork>();

        await writer.WriteAsync(envelope, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
