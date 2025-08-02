using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace Infrastructure.Middlewares
{
	public class ExceptionHandlingMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ExceptionHandlingMiddleware> _logger;
		private readonly IHostEnvironment _env;

		public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
		{
			_next = next;
			_logger = logger;
			_env = env;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context); 
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"[Exception] Unhandled error occurred: {ex.Message}");
				await HandleExceptionAsync(context, ex);
			}
		}

		private Task HandleExceptionAsync(HttpContext context, Exception exception)
		{
			context.Response.ContentType = "application/json";
			context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

			var response = _env.IsDevelopment()
				? new
				{
					message = exception.Message,
					stackTrace = exception.StackTrace
				}
				: new
				{
					message = "Unexpected Error happen, please try again later..",
					stackTrace = (string?)null
				};


			var json = JsonSerializer.Serialize(response);
			return context.Response.WriteAsync(json);
		}
	}

}
