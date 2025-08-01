using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, Result>
	{
		private readonly IUserReposatory _userRepository;
		private readonly ILogger<SendOTPHandler> _logger;

		public ResetPasswordHandler(IUserReposatory userRepository, ILogger<SendOTPHandler> logger)
		{
			_userRepository = userRepository;
			_logger = logger;
		}

		public async Task<Result> Handle(ResetPasswordCommand command, CancellationToken cancellationToken)
		{
			if (command == null)
			{
				_logger.LogWarning("Reset Password command is null or Empty ");
				return Result.Fail("Invailed command ");
			}

			_logger.LogInformation("Handling Reset Password for Email: {Email}", command.Email);


			var request = new ResetPasswordRequest
			{
				Email = command.Email,
				OTP = command.OTP,
				NewPassword = command.NewPassword,
				ConfirmPassword = command.ConfirmPassword,
			};

			var result = await _userRepository.ResetPassword(request);
			if (result.IsFailed)
			{
				_logger.LogError("Reset Password failed for Email: {Email} with errors: {@Errors}", request.Email, result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("Reset Password successful for Email: {Email}", request.Email);
			return Result.Ok();
		}
	}

}

