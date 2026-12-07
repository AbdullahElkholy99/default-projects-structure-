namespace MedRepTracking.Entities.Common;

using MedRepTracking.Entities.DomainEvents;

/// <summary>
/// Base for every aggregate root in the domain. Audit + soft-delete fields are populated by
/// the infrastructure audit interceptor; domain events are collected here and dispatched by
/// the UnitOfWork after SaveChanges.
/// <seealso cref="ISoftDeletable" />
/// <seealso cref="IAuditable" />
/// <seealso cref="IHasDomainEvents" />
/// </summary>
public abstract class BaseEntity : ISoftDeletable, IAuditable, IHasDomainEvents
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public Guid Id { get; protected set; } = Guid.NewGuid();

    public bool IsDeleted { get; set; } = false;

    public DateTimeOffset? DeletedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Guid? UpdatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>Soft delete: the row stays for audit and the query filter hides it from reads.</summary>
    public void MarkDeleted()
    {
        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Soft delete with auditor.</summary>
    public void MarkDeleted(Guid? by)
    {
        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
        UpdatedBy = by;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public virtual void MarkCreated(Guid? by)
    {
        CreatedAt = DateTimeOffset.UtcNow;
        CreatedBy = by;
    }

    public virtual void MarkUpdated(Guid? by)
    {
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = by;
    }
}
