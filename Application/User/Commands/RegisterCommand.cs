using Application.common;
using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.Commands
{
	public sealed class RegisterCommand:IRequest<Result>
	{
		public RegisterCommand(string username, string email, string password)
		{
			Username = username;
			Email = email;
			Password = password;
		}

		public string Username { get; set; } = string.Empty;
		[EmailAddress]
		public string Email { get; set; } = string.Empty;
		[PasswordPropertyText]
		public string Password { get; set; } = string.Empty;
	}
}

