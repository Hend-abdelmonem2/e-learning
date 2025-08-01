using Application.User.Commands;
using Application.User.Reposatories;
using Domain.Entities.User;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class UserRegisterHandler : IRequestHandler<RegisterCommand, Result>
	{
		private readonly IUserReposatory _userRepository;
		private readonly ILogger<UserRegisterHandler> _logger;

		public UserRegisterHandler(IUserReposatory userRepository, ILogger<UserRegisterHandler> logger)
		{
			_userRepository = userRepository;
			_logger = logger;
		}

		public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
		{ 
			_logger.LogInformation("Handling user registration for {Email}", request.Email);

			var user = new AppUser()
			{
				UserName = request.Username,
				Email = request.Email,
				PasswordHash= request.Password

			};
			var result = await _userRepository.Register(user);
			if (result.IsFailed)
			{
				_logger.LogError("User registration failed for {Email} with errors: {@Errors}", request.Email, result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("User registration successful for {Email}", request.Email);
			return Result.Ok();
		}
	}
}
