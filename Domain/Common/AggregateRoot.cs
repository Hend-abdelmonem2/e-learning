namespace Domain;

public abstract class AggregateRoot : EntityBase
{
	private readonly List<IDomainEvent> _domainEvents = new();
	public IReadOnlyList<IDomainEvent> GetDomainEvents => _domainEvents;

	protected AggregateRoot(Guid id) : base(id) { }
	protected AggregateRoot() : base() { }

	protected void AddDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);

	public void ClearDomainEvents() => _domainEvents.Clear();
}

