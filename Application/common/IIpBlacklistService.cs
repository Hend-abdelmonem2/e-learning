

using Domain.Entities.User;
using FluentResults;

namespace Application.common
{
	public interface IIpBlacklistService
	{
		Task<Result<bool>> IsBlacklisted(string ip);
		Task<Result> AddToBlacklist(string ip, string reason, TimeSpan? duration = null);
		Task<Result<IEnumerable<BlacklistEntry>>> GetBlacklistedIps();
		Task<Result<BlacklistEntry?>> GetBlacklistEntry(string ip);
		Task<Result> RemoveFromBlacklist(string ip);
		Task<Result> ClearBlacklist();
		Task<Result> IncreaseBlockedduration(string ip,TimeSpan value);
		Task<Result> DecreaseBlockedduration(string ip, TimeSpan value);
	}


}
