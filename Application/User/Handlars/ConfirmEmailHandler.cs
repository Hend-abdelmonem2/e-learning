using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand, Result>
	{
		private readonly IUserReposatory _userRepository;
		public ConfirmEmailHandler(IUserReposatory userRepository)
		{
			_userRepository = userRepository;

		}
		public async Task<Result> Handle(ConfirmEmailCommand command, CancellationToken cancellationToken)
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
			
			return Result.Ok();
		}
	}

}

