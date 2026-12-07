namespace MedRepTracking.Infrastructure.Repositories;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Common;
using MedRepTracking.Entities.DomainEvents;
using MedRepTracking.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MedRepTracking.Core.Abstractions.Auth;

/// <summary>
/// Unit of work: repositories never call SaveChanges. Saves persist the aggregate graph,
/// collect every raised domain event, clear them, and publish them through MediatR after the
/// database round-trip (still inside the transaction opened by TransactionBehavior).
/// Swap point for a future outbox implementation.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly AppDbContext _context;
    private readonly IPublisher _publisher;
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IPermissionRepository _permissions;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IEmailTokenRepository _emailTokens;
    private readonly IPasswordResetTokenRepository _passwordResetTokens;
    private bool _disposed;

    public UnitOfWork(
        AppDbContext context,
        IPublisher publisher,
        IUserRepository users,
        IRoleRepository roles,
        IPermissionRepository permissions,
        IRefreshTokenRepository refreshTokens,
        IEmailTokenRepository emailTokens,
        IPasswordResetTokenRepository passwordResetTokens)
    {
        _context = context;
        _publisher = publisher;
        _users = users;
        _roles = roles;
        _permissions = permissions;
        _refreshTokens = refreshTokens;
        _emailTokens = emailTokens;
        _passwordResetTokens = passwordResetTokens;
    }

    public IUserRepository Users => _users;

    public IRoleRepository Roles => _roles;

    public IPermissionRepository Permissions => _permissions;

    public IRefreshTokenRepository RefreshTokens => _refreshTokens;

    public IEmailTokenRepository EmailTokens => _emailTokens;

    public IPasswordResetTokenRepository PasswordResetTokens => _passwordResetTokens;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = CollectDomainEvents();

        var saved = await _context.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in domainEvents)
        {
            await _publisher.Publish(CreateNotification(domainEvent), cancellationToken);
        }

        // Event handlers may write audit entries (or other side effects) through the same
        // context; persist those within the still-open transaction so audit is never lost.
        if (_context.ChangeTracker.HasChanges())
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        return saved;
    }

    public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var existing = _context.Database.CurrentTransaction;
        if (existing is not null)
        {
            return new NoOpTransaction();
        }

        var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        return new EfTransaction(transaction);
    }

    private sealed class NoOpTransaction : ITransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RollbackAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private IReadOnlyList<IDomainEvent> CollectDomainEvents()
    {
        // Not every aggregate root inherits BaseEntity (ApplicationUser derives from
        // IdentityUser<Guid>), so discover them through the IHasDomainEvents marker.
        var entities = _context.ChangeTracker.Entries()
            .Select(entry => entry.Entity)
            .OfType<IHasDomainEvents>()
            .ToList();

        var events = entities
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        foreach (var entity in entities)
        {
            entity.ClearDomainEvents();
        }

        return events;
    }

    private static INotification CreateNotification(IDomainEvent domainEvent)
    {
        var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
        return (INotification)Activator.CreateInstance(notificationType, domainEvent)!;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _context.Dispose();
            _disposed = true;
        }
    }
}