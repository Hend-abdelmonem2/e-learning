using Domain;
using Domain.OutBox;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Persistence.Data;
using Polly;
using Polly.Retry;



namespace Background.BackgroundJobs.OutBoxJobs
{ 

	#region OutBox Processor Job using Quartz
	//[DisallowConcurrentExecution]
	//public class ProccessOutBoxMessagesJob : IJob
	//{
	//	private readonly IPublisher publisher;
	//	private readonly ApplicationDbContext dbContext;
	//	private readonly ILogger<ProccessOutBoxMessagesJob> logger;
	//	public ProccessOutBoxMessagesJob(IPublisher publisher,ApplicationDbContext context,
	//		ILogger<ProccessOutBoxMessagesJob> logger)
	//	{
	//		this.publisher = publisher;
	//		dbContext = context;
	//		this.logger = logger;

	//	}
	//	public async Task Execute(IJobExecutionContext context)
	//	{
	//		List<OutBoxMessage> outboxMessages =await dbContext
	//			.Set<OutBoxMessage>().
	//			 Where(x => x.ProcessedOnUtc == null)
	//			 .Take(20)
	//			.ToListAsync(context.CancellationToken);

	//		foreach (var message in outboxMessages)
	//		{
	//			IDomainEvent? domainEvent =
	//				JsonConvert.DeserializeObject<IDomainEvent>(message.Content);

	//			if (domainEvent == null)
	//			{
	//				logger.LogError("Could not deserialize the domain event. MessageId: {MessageId}", message.Id);

	//				message.Error = "Could not deserialize the domain event.";
	//				message.ProcessedOnUtc = DateTime.UtcNow;
	//				await dbContext.SaveChangesAsync(context.CancellationToken);
	//				continue;

	//			}

	//			AsyncRetryPolicy policy = Policy
	//			                 .Handle<Exception>()
	//			                 .WaitAndRetryAsync(3,attemps=>
	//			                  TimeSpan.FromSeconds(50 * attemps));

	//			PolicyResult result = await policy.ExecuteAndCaptureAsync(
	//				() => publisher.Publish(domainEvent, context.CancellationToken)
	//				);

	//			message.Error = result.FinalException?.Message;
	//			message.ProcessedOnUtc = DateTime.UtcNow;
		

	//			try
	//			{
	//				await dbContext.SaveChangesAsync(context.CancellationToken);
	//			}
	//			catch (DbUpdateException ex)
	//			{
	//				logger.LogError(ex, "Could not update the outbox message as processed. MessageId: {MessageId}", message.Id);
	//				message.Error = ex.Message;
	//				await dbContext.SaveChangesAsync(context.CancellationToken);
	//				continue;
	//			}


	//		}
			 





	//	}
	//}
#endregion

public class OutboxProcessor
	{
		private readonly IPublisher publisher;
		private readonly ApplicationDbContext dbContext;
		private readonly ILogger<OutboxProcessor> logger;

		public OutboxProcessor(IPublisher publisher, ApplicationDbContext context,
			ILogger<OutboxProcessor> logger)
		{
			this.publisher = publisher;
			dbContext = context;
			this.logger = logger;
		}

		public async Task ProcessOutboxMessages(CancellationToken cancellationToken = default)
		{
			var outboxMessages = await dbContext
				.Set<OutBoxMessage>()
				.Where(x => x.ProcessedOnUtc == null)
				.Take(20)
				.ToListAsync(cancellationToken);

			foreach (var message in outboxMessages)
			{
				IDomainEvent? domainEvent =
					JsonConvert.DeserializeObject<IDomainEvent>(message.Content);

				if (domainEvent == null)
				{
					logger.LogError("Could not deserialize the domain event. MessageId: {MessageId}", message.Id);

					message.Error = "Could not deserialize the domain event.";
					message.ProcessedOnUtc = DateTime.UtcNow;
					await dbContext.SaveChangesAsync(cancellationToken);
					continue;
				}

				AsyncRetryPolicy policy = Policy
					.Handle<Exception>()
					.WaitAndRetryAsync(3, attempts =>
						TimeSpan.FromSeconds(5 * attempts));

				PolicyResult result = await policy.ExecuteAndCaptureAsync(
					() => publisher.Publish(domainEvent, cancellationToken)
				);
				message.Error = result.FinalException?.Message;
				message.ProcessedOnUtc = DateTime.UtcNow;


				try
				{
					await dbContext.SaveChangesAsync(cancellationToken);
				}
				catch (DbUpdateException ex)
				{
					logger.LogError(ex, "Could not update the outbox message as processed. MessageId: {MessageId}", message.Id);
					message.Error = ex.Message;
					await dbContext.SaveChangesAsync(cancellationToken);
					continue;
				}
			}
		}
	}

}
