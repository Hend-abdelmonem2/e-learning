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


		public UserRegisterHandler(IUserReposatory userRepository)
		{
			_userRepository = userRepository;
		}

		public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
		{ 
			

			var user = new AppUser()
			{
				UserName = request.Username,
				Email = request.Email,
				PasswordHash= request.Password

			};
			var result = await _userRepository.Register(user);
			if (result.IsFailed)
			{
				
				return Result.Fail(result.Errors);
			}
			
			return Result.Ok();
		}
	}
}
