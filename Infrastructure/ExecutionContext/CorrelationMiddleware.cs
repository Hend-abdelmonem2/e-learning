using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using Serilog.Context;
using System;
using System.Threading.Tasks;

namespace Infrastructure.ExecutionContext
{
	public class CorrelationMiddleware
	{
		internal const string CorrelationIdHeaderkey = "X-Correlation-ID";
		private readonly RequestDelegate _next;

		public CorrelationMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context)
		{
		
			string correlationId = context.Request.Headers.ContainsKey(CorrelationIdHeaderkey)
				? context.Request.Headers[CorrelationIdHeaderkey].ToString()
				: Guid.NewGuid().ToString();

	
			context.Request.Headers[CorrelationIdHeaderkey] = correlationId;

		
			context.Response.OnStarting(() =>
			{
				context.Response.Headers[CorrelationIdHeaderkey] = correlationId;
				return Task.CompletedTask;
			});

			using (LogContext.PushProperty("CorrelationId", correlationId))
			{
				await _next(context);
			}
		}
	}
}
