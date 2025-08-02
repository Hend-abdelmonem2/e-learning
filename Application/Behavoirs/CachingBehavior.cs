using Application.common;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Behavoirs
{
	/// <summary>
	/// Pipeline behavior for caching responses of MediatR requests implementing <see cref="ICachableQuery"/>.
	/// </summary>
	/// <typeparam name="TRequest">The type of the request, must implement <see cref="ICachableQuery"/>.</typeparam>
	/// <typeparam name="TResponse">The type of the response.</typeparam>
	public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
		where TRequest : ICachableQuery
	{
		private readonly IMemoryCache _cache;

		/// <summary>
		/// Initializes a new instance of the <see cref="CachingBehavior{TRequest, TResponse}"/> class.
		/// </summary>
		/// <param name="cache">The memory cache instance.</param>
		public CachingBehavior(IMemoryCache cache)
		{
			_cache = cache;
		}

		/// <summary>
		/// Handles the caching logic for the request. If caching is enabled and a cached response exists, returns it.
		/// Otherwise, executes the next handler, caches the response, and returns it.
		/// </summary>
		/// <param name="request">The request instance.</param>
		/// <param name="next">The next handler delegate in the pipeline.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The response, either from cache or from the next handler.</returns>
		public async Task<TResponse> Handle(
			TRequest request,
			RequestHandlerDelegate<TResponse> next,
			CancellationToken cancellationToken)
		{
			if (!request.UseCache)
			{
				return await next();
			}

			if (_cache.TryGetValue(request.CacheKey, out TResponse cachedResponse))
			{
				return cachedResponse!;
			}

			var response = await next();
			_cache.Set(request.CacheKey, response, request.SlidingExpiration);
			return response;
		}
	}
}
