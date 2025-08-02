using Application.common;
using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, Result>
	{
		private readonly IUserReposatory _userRepository;
		private readonly IExecutionContextAccessor _executionContextAccessor;
		public ChangePasswordHandler(IUserReposatory userRepository,  IExecutionContextAccessor executionContextAccessor)
		{
			_userRepository = userRepository;
	
			_executionContextAccessor = executionContextAccessor;
		}
		public async Task<Result> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
		{
			if (command == null)
			{
		
				return Result.Fail("Invailed command ");
			}

			var userId = _executionContextAccessor.UserId;


			var request = new ChangePasswordRequest
			{
				CurrentPassword = command.CurrentPassword,
				NewPassword = command.NewPassword,
			};

			var result = await _userRepository.ChangePassword(request);
			if (result.IsFailed)
			{
				
				return Result.Fail(result.Errors);
			}

			return Result.Ok();
		}
	}

}

