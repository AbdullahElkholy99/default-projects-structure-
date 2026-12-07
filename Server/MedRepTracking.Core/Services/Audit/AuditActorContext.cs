namespace MedRepTracking.Core.Services.Audit;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Entities.Audit;

/// <summary>
/// Resolves the actor from the existing <see cref="ICurrentUser"/> abstraction so identity
/// handling stays consistent with the rest of the application. No HTTP-specific logic here.
/// </summary>
public sealed class AuditActorContext : IAuditActorContext
{
    private readonly ICurrentUser _currentUser;

    public AuditActorContext(ICurrentUser currentUser) => _currentUser = currentUser;

    /// <inheritdoc />
    public AuditActorSnapshot Current =>
        _currentUser.IsAuthenticated && _currentUser.UserId is { } userId
            ? AuditActorSnapshot.ForUser(userId)
            : AuditActorSnapshot.Anonymous;
}
