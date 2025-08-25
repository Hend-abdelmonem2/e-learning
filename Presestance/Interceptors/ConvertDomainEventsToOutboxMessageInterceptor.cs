using Domain;
using Domain.OutBox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Newtonsoft.Json;


namespace Persistence.Interceptors
{
	public sealed class ConvertDomainEventsToOutboxMessageInterceptor
		: SaveChangesInterceptor
	{
		public override ValueTask<InterceptionResult<int>> 
			SavingChangesAsync(DbContextEventData eventData, 
			InterceptionResult<int> result, CancellationToken 
			cancellationToken = default)
		{
			DbContext? context = eventData.Context;
			if (context == null) 
				return base.SavingChangesAsync(eventData, result, cancellationToken);

			var events = context.ChangeTracker
										.Entries<AggregateRoot>()
										.Select(e => e.Entity)
										.SelectMany(aggregateroot=>
										{
											var domainEvents = aggregateroot.GetDomainEvents;
											aggregateroot.ClearDomainEvents();
											return domainEvents;
										})
										.Select(domainEvent => new OutBoxMessage
										{
											Id = Guid.NewGuid(),
											OccurredOnUtc = DateTime.UtcNow,
											Type = domainEvent.GetType().Name!,
											Content = JsonConvert.SerializeObject(
												domainEvent, 
												new JsonSerializerSettings
												{
											      TypeNameHandling = TypeNameHandling.All
												})
										})
										.ToList();

			context.Set<OutBoxMessage>().AddRange(events);
			
		
			return base.SavingChangesAsync(eventData, result, cancellationToken);
		}
	}
}
