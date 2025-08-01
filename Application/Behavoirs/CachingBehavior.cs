using Application.common;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
namespace Application.Behavoirs
{
	public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
		where TRequest : ICachableQuery
	{
		private readonly IMemoryCache _cache;

		public CachingBehavior(IMemoryCache cache)
		{
			_cache = cache;
		}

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
