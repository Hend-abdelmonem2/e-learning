using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Application.common.Email;
using FluentResults;
using Microsoft.Extensions.Logging;
using MailKit.Security;

namespace Infrastructure.EmailServices
{
	public class EmailSenderService : IEmailSender
	{
		private readonly IConfiguration _configuration;
		private readonly ILogger<EmailSenderService> _logger;

		public EmailSenderService(IConfiguration configuration, ILogger<EmailSenderService> logger)
		{
			_configuration = configuration;
			_logger = logger;
		}

		public async Task<Result> SendAsync(string to, string subject, string body)
		{
			var emailSettings = _configuration.GetSection("EmailSettings");
			var smtpServer = emailSettings["SmtpServer"];
			var port = int.Parse(emailSettings["Port"]);
			var username = emailSettings["Username"];
			var password = emailSettings["Password"];
			var fromEmail = emailSettings["FromEmail"];

			if (string.IsNullOrEmpty(smtpServer) || port <= 0 ||
				string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fromEmail))
			{
				_logger.LogError("Email settings are not configured properly.");
				return Result.Fail("Email settings are not configured properly.");
			}

			if (string.IsNullOrEmpty(to) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(body))
			{
				_logger.LogError("Email parameters cannot be null or empty.");
				return Result.Fail("Email parameters cannot be null or empty.");
			}

			using var client = new SmtpClient();
			try
			{
				await client.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls);
				await client.AuthenticateAsync(username, password);

				var message = new MimeMessage();
				message.From.Add(MailboxAddress.Parse(fromEmail));
				message.To.Add(MailboxAddress.Parse(to));
				message.Subject = subject;

				var builder = new BodyBuilder
				{
					TextBody = "Your email client does not support HTML. Please use a modern email client.",
					HtmlBody = body
				};
				message.Body = builder.ToMessageBody();

				await client.SendAsync(message);
				_logger.LogInformation("Email sent successfully to {To} with subject {Subject}", to, subject);

				return Result.Ok();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to send email to {To}", to);
				return Result.Fail($"Failed to send email: {ex.Message}");
			}
			finally
			{
				await client.DisconnectAsync(true);
			}
		}
	}
}
