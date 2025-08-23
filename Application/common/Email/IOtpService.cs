using Domain.Entities.User;
using DomainShared.Enums;
using FluentResults;

namespace Application.common.Email
{
	public interface IOtpService
	{
		Task<Result> SendOtpAsync(AppUser user, purpose purpose);
		Task<Result> VerifyOtpAsync( string email,string code);
	}
}
