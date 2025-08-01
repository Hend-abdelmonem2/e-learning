

namespace Application.common
{
	public interface ICachableQuery
	{
		string CacheKey { get; }
		bool UseCache { get; }
		TimeSpan SlidingExpiration { get; }
	}

}
