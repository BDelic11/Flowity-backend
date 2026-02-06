namespace Flowity.Domain.Abstractions;

public abstract class Entity
{
    private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();
    protected Entity(Guid id)
    {
        Id = id;
    }
    public Guid Id { get; init; }
    
    public IReadOnlyCollection<IDomainEvent> GetDomainEvents => _domainEvents.ToList();

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
}