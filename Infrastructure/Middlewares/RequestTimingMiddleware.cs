using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Infrastructure.Middlewares
{
	public class RequestTimingMiddleware : IMiddleware
	{
		private readonly ILogger<RequestTimingMiddleware> _logger;

		public RequestTimingMiddleware(ILogger<RequestTimingMiddleware> logger)
		{
			_logger = logger;
		}

		public async Task InvokeAsync(HttpContext context, RequestDelegate next)
		{
			var stopwatch = Stopwatch.StartNew();

			await next(context);

			stopwatch.Stop();

			var elapsedMs = stopwatch.ElapsedMilliseconds;
			var path = context.Request.Path;

			_logger.LogInformation($"[Timing] Request to {path} took {elapsedMs} ms.");
		}
	}




}
