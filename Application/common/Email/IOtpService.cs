using Domain.Entities.User;
using FluentResults;

namespace Application.common.Email
{
	public interface IOtpService
	{
		Task<Result> SendOtpAsync(AppUser user);
		Task<Result> VerifyOtpAsync( string email,string code);
	}
}
