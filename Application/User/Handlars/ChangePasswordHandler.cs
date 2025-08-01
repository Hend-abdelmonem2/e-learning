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
		private readonly ILogger<ChangePasswordHandler> _logger;
		private readonly IExecutionContextAccessor _executionContextAccessor;
		public ChangePasswordHandler(IUserReposatory userRepository, ILogger<ChangePasswordHandler> logger, IExecutionContextAccessor executionContextAccessor)
		{
			_userRepository = userRepository;
			_logger = logger;
			_executionContextAccessor = executionContextAccessor;
		}
		public async Task<Result> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
		{
			if (command == null)
			{
				_logger.LogWarning("Change Password command is null or Empty ");
				return Result.Fail("Invailed command ");
			}

			var userId = _executionContextAccessor.UserId;

			_logger.LogInformation("Handling Change Password for UserId: {UserId}", userId);
			var request = new ChangePasswordRequest
			{
				CurrentPassword = command.CurrentPassword,
				NewPassword = command.NewPassword,
			};

			var result = await _userRepository.ChangePassword(request);
			if (result.IsFailed)
			{
				_logger.LogError("Change Password failed for UserId: {UserId} with errors: {@Errors}", userId, result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("Change Password successful for UserId: {UserId}", userId);
			return Result.Ok();
		}
	}

}

