using Application.common;
using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
namespace Application.User.Handlars
{
	public class AddRoleToUserHandler : IRequestHandler<AddRoleToUserCommand, Result>
	{
		private readonly IUserReposatory _userRepository;
		private readonly ILogger<AddRoleToUserHandler> _logger;
		private readonly IExecutionContextAccessor _executionContextAccessor;
		public AddRoleToUserHandler(IUserReposatory userRepository, ILogger<AddRoleToUserHandler> logger, IExecutionContextAccessor executionContextAccessor)
		{
			_userRepository = userRepository;
			_logger = logger;
			this._executionContextAccessor = executionContextAccessor;
		}

		public async Task<Result> Handle(AddRoleToUserCommand command, CancellationToken cancellationToken)
		{
			if (command == null)
			{
				_logger.LogError("Invalid command");
				return Result.Fail("Invalid command");
			}

			var email = command.Email;
			var role = command.Role;
			var userId = _executionContextAccessor.UserId;
			if (string.IsNullOrEmpty(email) || role == null)
			{
				_logger.LogError("Email or role is null or empty");
				return Result.Fail("Email or role cannot be null or empty");
			}

			if(Guid.Equals(userId, Guid.Empty))
			{
				_logger.LogError("UserId is empty");
				return Result.Fail("UserId cannot be empty");
			}

			var request = new AddRoleToUserRequest
			{
				Email = command.Email,
				Role = command.Role
			};
		
			var result = await _userRepository.AddRoleToUser(request);
			if (result.IsFailed)
			{
				_logger.LogError("Failed to add role to user: {Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("Role {Role} added to user {UserId} successfully", command.Role, userId);
			return Result.Ok();
		}
	}
}
