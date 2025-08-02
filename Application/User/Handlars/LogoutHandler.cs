using Application.User.Commands;
using Application.User.Reposatories;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class LogoutHandler : IRequestHandler<LogoutCommand, Result>
	{
		private readonly IUserReposatory _userRepository;

		public LogoutHandler(IUserReposatory userRepository)
		{
			_userRepository = userRepository;

		}
		public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
		{
	
			var result = await _userRepository.Logout();
			if (result.IsFailed)
			{
			
				return Result.Fail(result.Errors);
			}

			return Result.Ok();
		}
	}

}
