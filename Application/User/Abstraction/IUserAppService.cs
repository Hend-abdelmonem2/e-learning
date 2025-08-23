using Contract.User.Request;
using Contract.User.Response;
using DomainShared.Enums;
using FluentResults;
namespace Application.User.Abstraction
{
	public interface IUserAppService
	{
		Task<Result> Register(RegisterRequest request,CancellationToken cancellationToken);
		Task<Result<TokensDto>> Login(LoginRequest request, CancellationToken cancellationToken);
		Task<Result<TokensDto>> RefreshToken(RefreshTokenRequest refreshToken,CancellationToken cancellationToken);

		Task<Result<OTPResponse>> SendOTP(SendOtpRequest request, CancellationToken cancellationToken);

		Task<Result> ResetPassword(ResetPasswordRequest request,CancellationToken cancellationToken);

		Task<Result> ChangePassword(ChangePasswordRequest request,CancellationToken cancellationToken);

		Task<Result<OTPResponse>> ConfirmEmail(ConfirmEmailRequest request, CancellationToken cancellationToken);
		Task<Result> Logout(CancellationToken cancellationToken);

		Task<Result> AddRoleToUser(AddRoleToUserRequest request);
		Task<Result<OTPResponse>> VerifyOTP(VerifiyOTPRequest request, CancellationToken cancellationToken);


	}


}
