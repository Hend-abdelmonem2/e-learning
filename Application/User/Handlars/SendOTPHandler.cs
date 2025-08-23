using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using Contract.User.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class SendOTPHandler : IRequestHandler<SendOTPCommand, Result<OTPResponse>>
	{
		private readonly IUserReposatory _userRepository;

		public SendOTPHandler(IUserReposatory userRepository)
		{
			_userRepository = userRepository;

		}
		public async Task<Result<OTPResponse>> Handle(SendOTPCommand command, CancellationToken cancellationToken)
		{
			if(command == null)
			{
				return Result.Fail("Invailed command ");
			}

			var request = new SendOtpRequest
			{
				Email = command.Email,
				Purpose = command.Purpose
			};

			var result = await _userRepository.SendOTP(request);
			if (result.IsFailed)
			{
				
				return Result.Fail(result.Errors);
			}

			return Result.Ok(result.Value);
		}
	}
}
