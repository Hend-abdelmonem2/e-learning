using Application.common.Email;
using Microsoft.Extensions.Logging;

namespace Background.BackgroundJobs.EventJobs.Jobs
{
	public class SendWelcomeEmailJob
	{
		private readonly IEmailSender _emailSender;
		private readonly ILogger<SendWelcomeEmailJob> _logger;

		public SendWelcomeEmailJob(IEmailSender emailSender, ILogger<SendWelcomeEmailJob> logger)
		{
			_emailSender = emailSender;
			_logger = logger;
		}

		public async Task SendWelcomeEmail(string toEmail)
		{
			try
			{
				string subject = "Welcome to Our Service!";
				string body = "<h1>Welcome!</h1><p>Thank you for joining our service. We're excited to have you on board!</p>";

				var result = await _emailSender.SendAsync(toEmail, subject, body);

				if (result.IsFailed)
				{
					var errors = string.Join(", ", result.Errors.Select(e => e.Message));
					_logger.LogError(" Failed to send welcome email to {Email}. Errors: {Errors}", toEmail, errors);

					throw new InvalidOperationException($"Failed to send email: {errors}");
				}

				_logger.LogInformation(" Welcome email sent successfully to {Email}", toEmail);
			}
			catch (Exception ex)
			{
				_logger.LogCritical(ex, " Unexpected error while sending welcome email to {Email}", toEmail);
				throw;
			}
		}
	}
}
