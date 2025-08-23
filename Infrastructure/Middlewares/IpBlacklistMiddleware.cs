using Application.common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;


namespace Infrastructure.Middlewares
{
	public class IpBlacklistMiddleware : IMiddleware
	{

		private readonly ILogger<IpBlacklistMiddleware> _logger;
		private readonly IIpBlacklistService _ipBlacklistService;

		public IpBlacklistMiddleware(ILogger<IpBlacklistMiddleware> logger, IIpBlacklistService ipBlacklistService)
		{
			_logger = logger;
			this._ipBlacklistService = ipBlacklistService;
		}

		public async Task InvokeAsync(HttpContext context, RequestDelegate next)
		{
			var remoteIp = context.Connection.RemoteIpAddress?.ToString();

			var isBlocked = await _ipBlacklistService.IsBlacklisted(remoteIp);

			if (isBlocked.IsFailed)
			{
				_logger.LogError($"Failed to check if IP {remoteIp} is blacklisted: {string.Join(", ", isBlocked.Errors.Select(e => e.Message))}");
				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				await context.Response.WriteAsync("Internal Server Error: Failed to check IP blacklist status.");
				return;
			}

			if (isBlocked.Value) // IP is blacklisted
			{
				_logger.LogWarning($"Blocked IP: {remoteIp}");
				context.Response.StatusCode = StatusCodes.Status403Forbidden;

				var entry = await _ipBlacklistService.GetBlacklistEntry(remoteIp);
				if (entry.IsFailed)
				{
					_logger.LogError($"Failed to retrieve blacklist entry for IP {remoteIp}");
					await context.Response.WriteAsync("Forbidden: Your IP is blocked (error retrieving details).");
					return;
				}

				_logger.LogInformation($"Blacklist entry for {remoteIp}: {entry.Value?.Reason}");
				var expiration = entry.Value?.ExpireAt;

				string message;
				if (expiration.HasValue)
				{
					var remaining = expiration.Value - DateTime.UtcNow;
					if (remaining.TotalSeconds > 0)
					{
						message = $"Forbidden: Your IP is blocked. Time left: {remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
					}
					else
					{
						message = "Forbidden: Your IP is blocked (expired, waiting for update).";
					}
				}
				else
				{
					message = "Forbidden: Your IP is blocked indefinitely.";
				}

				await context.Response.WriteAsync(message);
				return;
			}

			// IP is not blacklisted
			_logger.LogInformation($"IP {remoteIp} is not blacklisted.");
			await next(context);
		}

	}
}
