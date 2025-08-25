using Application.common;
using Domain;
using Domain.OutBox;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;

namespace Persistence.Idempontence
{
	public sealed class IdempontenceHandler<TDomailEvent> : IDomainEventHandler<TDomailEvent>
		where TDomailEvent : DomainEventBase
	{
		private readonly INotificationHandler<TDomailEvent> _decorated;
		private readonly ApplicationDbContext _dbContext;
		public IdempontenceHandler(INotificationHandler<TDomailEvent> innerHandler, ApplicationDbContext context)
		{
			_decorated = innerHandler;
			_dbContext = context;
		}
		public async Task HandleAsync(TDomailEvent notification, CancellationToken cancellationToken = default)
		{
			var consumer = _decorated.GetType().Name;

			if(await _dbContext.Set<OutBoxMessageConsumer>()
				.AnyAsync(o=>o.Id == notification.Id && o.Name == consumer,cancellationToken)
				)
			{
				return;
			}


			await _decorated.Handle(notification, cancellationToken);

			_dbContext.Set<OutBoxMessageConsumer>().Add(new OutBoxMessageConsumer
			{
				Id = notification.Id,
				Name = consumer
			});

			await _dbContext.SaveChangesAsync(cancellationToken);
		}
	}
}
