using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Application.common.Email;
using FluentResults;
using Microsoft.Extensions.Logging;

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
			if (string.IsNullOrEmpty(smtpServer) || port <= 0 || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fromEmail))
			{
				_logger.LogError("Email settings are not configured properly.");
				return Result.Fail(new Error("Email settings are not configured properly."));
			}
			if (string.IsNullOrEmpty(to) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(body))
			{
				_logger.LogError("Email parameters cannot be null or empty.");
				return Result.Fail(new Error("Email parameters cannot be null or empty."));
			}
			_logger.LogInformation("Attempting to send email to {To} with subject {Subject}", to, subject);


			using var client = new SmtpClient();

			try
			{
				await client.ConnectAsync(smtpServer, port, false);
				_logger.LogInformation("Connected to SMTP server {SmtpServer} on port {Port}", smtpServer, port);
				if (client.IsSecure)
				{
					_logger.LogInformation("Using secure connection to SMTP server.");
				}
				else
				{
					_logger.LogError("Failed to connect to SMTP server.");
					return Result.Fail(new Error("Failed to connect to SMTP server."));
				}
			
				await client.AuthenticateAsync(username, password);
				_logger.LogInformation("Authenticating with username {Username}", username);
				if (client.IsAuthenticated)
				{
					_logger.LogInformation("Successfully authenticated with SMTP server.");
				}
				else
				{
					_logger.LogError("Failed to authenticate with SMTP server.");
					return Result.Fail(new Error("Failed to authenticate with SMTP server."));
				}
				_logger.LogInformation("Preparing to send email from {FromEmail} to {To} with subject {Subject}", fromEmail, to, subject);


				var message = new MimeMessage();
				message.From.Add(MailboxAddress.Parse(fromEmail));
				message.To.Add(MailboxAddress.Parse(to));
				message.Subject = subject;
				message.Body = new TextPart("plain") { Text = body };

				 await client.SendAsync(message);
				_logger.LogInformation("Email sent successfully to {To} with subject {Subject}", to, subject);
		

				return Result.Ok();
			}
			catch (Exception ex)
			{
				return Result.Fail(new Error($"Failed to send email: {ex.Message}"));
			}
			finally
			{
				await client.DisconnectAsync(true);
				_logger.LogInformation("Disconnecting from SMTP server.");
			}

		
		}
	}
}
