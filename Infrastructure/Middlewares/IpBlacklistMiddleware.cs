using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Middlewares
{
	public class IpBlacklistMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<IpBlacklistMiddleware> _logger;
		private readonly HashSet<string> _blacklistedIps;

		public IpBlacklistMiddleware(RequestDelegate next, IConfiguration config, ILogger<IpBlacklistMiddleware> logger)
		{
			_next = next;
			_logger = logger;

			_blacklistedIps = config.GetSection("IpBlacklist").Get<string[]>()?.ToHashSet()
				?? new HashSet<string>();
		}

		public async Task InvokeAsync(HttpContext context)
		{
			var remoteIp = context.Connection.RemoteIpAddress?.ToString();

			_logger.LogInformation($"Incoming request from IP: {remoteIp}");

			if (_blacklistedIps.Contains(remoteIp))
			{
				_logger.LogWarning($"Blocked IP: {remoteIp}");
				context.Response.StatusCode = StatusCodes.Status403Forbidden;
				await context.Response.WriteAsync("Forbidden: Your IP is blocked.");
				return;
			}

			await _next(context);
		}
	}


}
