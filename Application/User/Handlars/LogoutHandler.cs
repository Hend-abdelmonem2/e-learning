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
		private readonly ILogger<LogoutHandler> _logger;
		public LogoutHandler(IUserReposatory userRepository, ILogger<LogoutHandler> logger)
		{
			_userRepository = userRepository;
			_logger = logger;
		}
		public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
		{
	
			var result = await _userRepository.Logout();
			if (result.IsFailed)
			{
				_logger.LogError("Logout failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("User logout successful ");
			return Result.Ok();
		}
	}

}
