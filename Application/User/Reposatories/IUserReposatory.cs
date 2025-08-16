
using Contract.User.Request;
using Contract.User.Response;
using Domain.Entities.User;
using DomainShared.Enums;
using FluentResults;

namespace Application.User.Reposatories
{
	public interface IUserReposatory
	{
		Task<Result> Register(AppUser request);
		Task<Result<TokensDto>> Login(LoginRequest request);
		Task<Result<TokensDto>> RefreshToken(string refreshToken);
		Task<Result<OTPResponse>> SendOTP(SendOtpRequest request);
		Task<Result> ResetPassword(ResetPasswordRequest request);
		Task<Result> ChangePassword(ChangePasswordRequest request);
		Task<Result<OTPResponse>> ConfirmEmail(ConfirmEmailRequest request);
		Task<Result> AddRoleToUser(AddRoleToUserRequest request);
		Task<Result<OTPResponse>> VerifyOTP(VerifiyOTPRequest request);
		Task<Result> Logout();
	}
}
