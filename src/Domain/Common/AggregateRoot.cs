namespace Domain.Common;

public class AggregateRoot<TId> : Entity<TId>
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public AggregateRoot(TId id) : base(id)
    {
    }

#pragma warning disable CA1030 // Use events where appropriate
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
#pragma warning restore CA1030 // Use events where appropriate
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}