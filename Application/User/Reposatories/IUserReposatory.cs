
using Contract.User.Request;
using Contract.User.Response;
using Domain.Entities.User;
using FluentResults;

namespace Application.User.Reposatories
{
	public interface IUserReposatory
	{
		Task<Result> Register(AppUser request);
		Task<Result<TokensDto>> Login(LoginRequest request);
		Task<Result<IEnumerable<UserPermissionDto>>> GetUserPermissions(Guid UserId);
		Task<Result<TokensDto>> RefreshToken(string refreshToken);
		Task<Result<OTPResponse>> SendOTP(string Email);
		Task<Result> ResetPassword(ResetPasswordRequest request);
		Task<Result> ChangePassword(ChangePasswordRequest request);
		Task<Result> ConfirmEmail(ConfirmEmailRequest request);
		Task<Result> Logout();
	}
}
