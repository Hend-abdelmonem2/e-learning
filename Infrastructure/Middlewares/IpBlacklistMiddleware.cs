using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Middlewares
{
	public class IpBlacklistMiddleware : IMiddleware
	{

		private readonly ILogger<IpBlacklistMiddleware> _logger;
		private readonly HashSet<string> _blacklistedIps;

		public IpBlacklistMiddleware(IConfiguration config, ILogger<IpBlacklistMiddleware> logger)
		{
		
			_logger = logger;

			_blacklistedIps = config.GetSection("IpBlacklist").Get<string[]>()?.ToHashSet()
				?? new HashSet<string>();
		}


		public async Task InvokeAsync(HttpContext context, RequestDelegate next)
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

			await next(context);
		}
	}


}
