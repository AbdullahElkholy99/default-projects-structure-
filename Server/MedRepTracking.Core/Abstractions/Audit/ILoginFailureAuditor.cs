namespace MedRepTracking.Core.Abstractions.Audit;

using MedRepTracking.Entities.Audit;

/// <summary>
/// Records a rejected sign-in attempt. The existing command transaction is deliberately not
/// used for failed logins because <c>TransactionBehavior</c> never commits failed results;
/// implementations must therefore persist only the audit row in an isolated boundary and must
/// never save the abandoned Identity lockout writes from the calling request.
/// </summary>
public interface ILoginFailureAuditor
{
    Task RecordAsync(AuthenticationFailureCategory category, CancellationToken cancellationToken = default);
}
