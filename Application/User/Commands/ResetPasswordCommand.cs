using FluentResults;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public sealed class ResetPasswordCommand:IRequest<Result> 
	{
		public ResetPasswordCommand(string email, string newPassword, string confirmPassword)
		{
			Email = email;
			NewPassword = newPassword;
			ConfirmPassword = confirmPassword;
		}

		[Required]
		public string Email { get; set; } = string.Empty;
	
		[Required]
		public string NewPassword { get; set; }

		public string ConfirmPassword { get; set; } = string.Empty;
	}
}
