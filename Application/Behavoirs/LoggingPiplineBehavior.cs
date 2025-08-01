using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
namespace Application.Behavoirs
{
	public class LoggingPiplineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
		where TRequest : IRequest<TResponse>
		where TResponse : Result
	{
		private readonly ILogger<LoggingPiplineBehavior<TRequest, TResponse>> _logger;

		public LoggingPiplineBehavior(ILogger<LoggingPiplineBehavior<TRequest, TResponse>> logger)
		{
			_logger = logger;
		}

		public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
		{
			var stopwatch = Stopwatch.StartNew();

			var requestName = typeof(TRequest).Name;
			var requestData = request.ToString();

			_logger.LogInformation("➡ Starting request {RequestName} at {StartTime} with data: {@RequestData}",
				requestName, DateTime.UtcNow, requestData);

			TResponse result;

			try
			{
				result = await next();
				stopwatch.Stop();

				if (result.IsFailed)
				{
					var errorsString = string.Join(" | ", result.Errors.Select(e => e.Message));

					_logger.LogError(" Request {RequestName} failed with error: {Error} at {Time} (Duration: {Duration} ms)",
						requestName, errorsString, DateTime.UtcNow, stopwatch.ElapsedMilliseconds);
				}
				else
				{
					_logger.LogInformation(" Completed request {RequestName} at {Time} (Duration: {Duration} ms) with result: {@Response}",
						requestName, DateTime.UtcNow, stopwatch.ElapsedMilliseconds, result);
				}

				return result;
			}
			catch (Exception ex)
			{
				stopwatch.Stop();
				_logger.LogError(ex, " Unhandled exception for request {RequestName} at {Time} (Duration: {Duration} ms)",
					requestName, DateTime.UtcNow, stopwatch.ElapsedMilliseconds);
				throw;
			}
		}
	}

}
