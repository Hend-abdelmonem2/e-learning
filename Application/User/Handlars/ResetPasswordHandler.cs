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


		public ResetPasswordHandler(IUserReposatory userRepository)
		{
			_userRepository = userRepository;

		}

		public async Task<Result> Handle(ResetPasswordCommand command, CancellationToken cancellationToken)
		{
			if (command == null)
			{
				
				return Result.Fail("Invailed command ");
			}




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
			
				return Result.Fail(result.Errors);
			}
			return Result.Ok();
		}
	}

}

