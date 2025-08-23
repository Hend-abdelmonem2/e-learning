using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using Contract.User.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand, Result<OTPResponse>>
	{
		private readonly IUserReposatory _userRepository;
		public ConfirmEmailHandler(IUserReposatory userRepository)
		{
			_userRepository = userRepository;

		}
		public async Task<Result<OTPResponse>> Handle(ConfirmEmailCommand command, CancellationToken cancellationToken)
		{
			if (command == null)
			{
				return Result.Fail("Invailed command ");
			}

			var request = new ConfirmEmailRequest
			{
				Email = command.Email,
				OTP = command.OTP
			};

			var result = await _userRepository.ConfirmEmail(request);
			if (result.IsFailed)
			{
				
				return Result.Fail(result.Errors);
			}
			
			return Result.Ok(result.Value);
		}
	}

}

