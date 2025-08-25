using MediatR;

namespace Domain;

public interface IDomainEvent:INotification
{
}

public abstract record DomainEventBase(Guid Id) : IDomainEvent;


