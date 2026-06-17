namespace Despensa360.Domain.Common;

public class AggregateRoot<TId>(TId id) : Entity<TId>(id)
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

#pragma warning disable CA1030 // Use events where appropriate
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
#pragma warning restore CA1030 // Use events where appropriate
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}