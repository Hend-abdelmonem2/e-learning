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


		public UserLoginHandlar(IUserReposatory userRepository)
		{
			_userRepository = userRepository;
	
		}

		public async Task<Result<TokensDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
		{
			var loginRequest = new LoginRequest
			{
				Email = request.Email,
				Password = request.Password
			};
			var result = await _userRepository.Login(loginRequest);
			if (result.IsFailed)
			{
				
				return Result.Fail(result.Errors);
			}
			return Result.Ok(result.Value);
		}
	}

}
