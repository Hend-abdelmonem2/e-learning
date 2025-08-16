using Application.User.Abstraction;
using Application.User.Commands;
using Contract.User.Request;
using Contract.User.Response;
using DomainShared.Enums;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User
{
	public sealed class UserAppService : IUserAppService
	{
		private readonly ILogger<UserAppService> _logger;
		private readonly ISender sender;

		public UserAppService(ILogger<UserAppService> logger, ISender sender)
		{
			_logger = logger;
			this.sender = sender;
		}

		public async Task<Result> AddRoleToUser(AddRoleToUserRequest request)
		{
			if (request == null)
			{
				_logger.LogError("UserAppService: AddRoleToUser called with null request");
				return Result.Fail("Invalid request");
			}
			var Email = request.Email;
			var role = request.Role;
			if (string.IsNullOrEmpty(Email) || role == null)
			{
				_logger.LogError("UserAppService: AddRoleToUser called with invalid parameters. Email: {Email}, Role: {Role}", Email, role);
				return Result.Fail("Email or role cannot be null or empty");
			}
			_logger.LogInformation("UserAppService: AddRoleToUser called for Email: {Email} with role: {Role}", Email, role);
			var result = await sender.Send(new AddRoleToUserCommand(Email, role));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: AddRoleToUser failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: AddRoleToUser completed successfully for Email: {Email} with role: {Role}", Email, role);
			return Result.Ok();
		}

		public async Task<Result> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: ChangePassword called with request: {@Request}", request);
			var result = await sender.Send(new ChangePasswordCommand(request.CurrentPassword,request.NewPassword));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: ChangePassword failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: ChangePassword completed successfully ");
			return Result.Ok();
		}

		public async Task<Result<OTPResponse>> ConfirmEmail(ConfirmEmailRequest request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: ConfirmEmail called with request: {@Request}", request);
			var result = await sender.Send(new ConfirmEmailCommand(request.Email, request.OTP));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: ConfirmEmail failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: ConfirmEmail completed successfully for Email: {Email}", request.Email);
			return Result.Ok(result.Value);
		}


		public async Task<Result<TokensDto>> Login(LoginRequest request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: Login called with request: {@Request}", request);

	         var result = await sender.Send(new LoginCommand(request.Email,request.Password));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: Login failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: Login completed successfully for user: {Email}", request.Email);
			return Result.Ok(result.Value);
		}

		public async Task<Result> Logout(CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: Logout called");
			var result = await sender.Send(new LogoutCommand());
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: Logout failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: Logout completed successfully");
			return Result.Ok();
		}

		public async Task<Result<TokensDto>> RefreshToken(RefreshTokenRequest refreshToken, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: RefreshToken called with refreshToken: {RefreshToken}", refreshToken);
			var result = await sender.Send(new RefreshTokenCommand(refreshToken.RefreshToken));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: RefreshToken failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: RefreshToken completed successfully for refreshToken: {RefreshToken}", refreshToken);
			return Result.Ok(result.Value);
		}

		public async Task<Result> Register(RegisterRequest request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: Register called with request: {@Request}", request);
			var result=await sender.Send(new RegisterCommand(request.UserName,request.Email, request.Password));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: Register failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: Register completed successfully for user: {Email}", request.Email);
			return Result.Ok();
		}

		public async Task<Result> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: Register called with request: {@Request}", request);
			var result = await sender.
				Send(new ResetPasswordCommand
				(request.Email, request.NewPassword, request.NewPassword));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: ResetPassword failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: ResetPassword completed successfully for user: {Email}", request.Email);
			return Result.Ok();

		}

		public async Task<Result<OTPResponse>> SendOTP(SendOtpRequest request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: SendOTP called for Email: {Email}", request.Email);
			var result = await sender.Send(new SendOTPCommand(request.Email,request.Purpose));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: SendOTP failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: SendOTP completed successfully for Email: {Email}", request.Email);
			return Result.Ok(result.Value);
		}

		public async Task<Result<OTPResponse>> VerifyOTP(VerifiyOTPRequest request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("UserAppService: VerifyOTP called with request: {@Request}", request);
			if (request == null)
			{
				_logger.LogError("UserAppService: VerifyOTP called with null request");
				return Result.Fail("Invalid request");
			}
			var result = await sender.Send(new VerifyOTPCommand(request.email,request.otp));
			if (result.IsFailed)
			{
				_logger.LogError("UserAppService: VerifyOTP failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("UserAppService: VerifyOTP completed successfully ");
			return Result.Ok(result.Value);
		}
	}
}
