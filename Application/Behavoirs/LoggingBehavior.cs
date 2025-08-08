using Application.common;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
namespace Application.Behavoirs
{
	public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
			where TRequest : IRequest<TResponse>
		{
			private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
	    	private readonly IExecutionContextAccessor _executionContextAccessor;

		    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger, IExecutionContextAccessor executionContextAccessor)
			{
				_logger = logger;
			  this._executionContextAccessor = executionContextAccessor;
		    }

			public async Task<TResponse> Handle(
				TRequest request,
				RequestHandlerDelegate<TResponse> next,
				CancellationToken cancellationToken)
			{
				var requestName = typeof(TRequest).Name;
			   var correlationId = _executionContextAccessor.CorrelationId;
			_logger.LogInformation("Handling request: {RequestName} {@Request} with correlationid : {correlationId}", requestName, request, correlationId);

				var stopwatch = Stopwatch.StartNew();

				try
				{
					var response = await next();

					stopwatch.Stop();
					_logger.LogInformation("Handled request: {RequestName} in {ElapsedMilliseconds}ms",
						requestName, stopwatch.ElapsedMilliseconds);

					return response;
				}
				catch (Exception ex)
				{
					stopwatch.Stop();
					_logger.LogError(ex, "Request {RequestName} failed in {ElapsedMilliseconds}ms",
						requestName, stopwatch.ElapsedMilliseconds);

					throw;
				}
			}
		}
}


