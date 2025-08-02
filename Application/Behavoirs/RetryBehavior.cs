using MediatR;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
namespace Application.Behavoirs
{
	public class RetryBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	where TRequest : IRequest<TResponse>
	{
		private readonly ILogger<RetryBehavior<TRequest, TResponse>> _logger;
		private readonly AsyncRetryPolicy _retryPolicy;

		public RetryBehavior(ILogger<RetryBehavior<TRequest, TResponse>> logger)
		{
			_logger = logger;

		
			_retryPolicy = Policy
				.Handle<TimeoutException>()
				.Or<HttpRequestException>()
				.Or<TaskCanceledException>()
				.Or<IOException>()
				.WaitAndRetryAsync(
					retryCount: 3,
					sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
					onRetry: (exception, timeSpan, retryCount, context) =>
					{
						logger.LogWarning(exception, "Retry {RetryCount} after {TimeSpan} due to {ExceptionMessage}", retryCount, timeSpan, exception.Message);
					});
		}

		public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
		{
			return await _retryPolicy.ExecuteAsync(async () =>
			{
				_logger.LogInformation("Executing request {RequestName} with retry policy", typeof(TRequest).Name);
				return await next();
			});
		}
	}

}
