using Contract.User.Response;
using FluentResults;
using MediatR;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public sealed class LoginCommand:IRequest<Result<TokensDto>>
	{
		public LoginCommand(string email, string password)
		{
			Email = email;
			Password = password;
		}

		public string Email { get; set; } = string.Empty;

		public string Password { get; set; } = string.Empty;
	}

}
