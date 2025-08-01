using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class SendOTPHandler : IRequestHandler<SendOTPCommand, Result<OTPResponse>>
	{
		private readonly IUserReposatory _userRepository;
		private readonly ILogger<SendOTPHandler> _logger;
		public SendOTPHandler(IUserReposatory userRepository, ILogger<SendOTPHandler> logger)
		{
			_userRepository = userRepository;
			_logger = logger;
		}
		public async Task<Result<OTPResponse>> Handle(SendOTPCommand command, CancellationToken cancellationToken)
		{
			if(command == null)
			{
				_logger.LogWarning("sendotp command is null or Empty ");
				return Result.Fail("Invailed command ");
			}

			_logger.LogInformation("Handling SendOTP for Email: {Email}", command.Email);

			var result = await _userRepository.SendOTP(command.Email);
			if (result.IsFailed)
			{
				_logger.LogError("SendOTP failed for Email: {Email} with errors: {@Errors}", command.Email, result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("SendOTP successful for Email: {Email}", command.Email);
			return Result.Ok(result.Value);
		}
	}
}
