using Application.User.events;
using Background.BackgroundJobs.EventJobs.Jobs;
using Hangfire;
using MediatR;


namespace Background.BackgroundJobs.EventJobs.Handlers
{
	public class UserRegisteredEventHandler : INotificationHandler<UserRegisteredEvent>
	{
		public Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
		{
			BackgroundJob.Enqueue<SendWelcomeEmailJob>(job =>
				job.SendWelcomeEmail(notification.Email));

			return Task.CompletedTask;
		}
	}

}
