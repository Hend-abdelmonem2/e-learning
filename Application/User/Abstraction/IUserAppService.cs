using Contract.User.Request;
using Contract.User.Response;
using FluentResults;
namespace Application.User.Abstraction
{
	public interface IUserAppService
	{
		Task<Result> Register(RegisterRequest request,CancellationToken cancellationToken);
		Task<Result<TokensDto>> Login(LoginRequest request, CancellationToken cancellationToken);
		Task<Result<IEnumerable<UserPermissionDto>>> GetUserPermissions(Guid UserId,CancellationToken cancellationToken);
		Task<Result<TokensDto>> RefreshToken(string refreshToken,CancellationToken cancellationToken);

		Task<Result<OTPResponse>> SendOTP(string Email, CancellationToken cancellationToken);

		Task<Result> ResetPassword(ResetPasswordRequest request,CancellationToken cancellationToken);

		Task<Result> ChangePassword(ChangePasswordRequest request,CancellationToken cancellationToken);

		Task<Result> ConfirmEmail(ConfirmEmailRequest request, CancellationToken cancellationToken);
		Task<Result> Logout(CancellationToken cancellationToken);

	}
}
