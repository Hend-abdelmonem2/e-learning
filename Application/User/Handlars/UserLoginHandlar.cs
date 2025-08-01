using Application.User.Commands;
using Application.User.Reposatories;
using Contract.User.Request;
using Contract.User.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class UserLoginHandlar : IRequestHandler<LoginCommand, Result<TokensDto>>
	{
		private readonly IUserReposatory _userRepository;
		private readonly ILogger<UserLoginHandlar> _logger;

		public UserLoginHandlar(IUserReposatory userRepository, ILogger<UserLoginHandlar> logger)
		{
			_userRepository = userRepository;
			_logger = logger;
		}

		public async Task<Result<TokensDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
		{
			_logger.LogInformation("Handling user login for {Email}", request.Email);
			var loginRequest = new LoginRequest
			{
				Email = request.Email,
				Password = request.Password
			};
			var result = await _userRepository.Login(loginRequest);
			if (result.IsFailed)
			{
				_logger.LogError("User login failed for {Email} with errors: {@Errors}", request.Email, result.Errors);
				return Result.Fail(result.Errors);
			}
			_logger.LogInformation("User login successful for {Email}", request.Email);
			return Result.Ok(result.Value);
		}
	}

}
