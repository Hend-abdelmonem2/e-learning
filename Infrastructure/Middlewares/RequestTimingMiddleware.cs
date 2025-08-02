using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Infrastructure.Middlewares
{
	public class RequestTimingMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<RequestTimingMiddleware> _logger;

		public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			var stopwatch = Stopwatch.StartNew();


			await _next(context);

			stopwatch.Stop();

			var elapsedMs = stopwatch.ElapsedMilliseconds;
			var path = context.Request.Path;

			_logger.LogInformation($"[Timing] Request to {path} took {elapsedMs} ms.");
		}
	}

}
