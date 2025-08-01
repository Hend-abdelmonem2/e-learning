using FluentResults;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public sealed class ResetPasswordCommand:IRequest<Result> 
	{
		public ResetPasswordCommand(string email, string oTP, string newPassword, string confirmPassword)
		{
			Email = email;
			OTP = oTP;
			NewPassword = newPassword;
			ConfirmPassword = confirmPassword;
		}

		[Required]
		public string Email { get; set; } = string.Empty;
		[Required]
		public string OTP { get; set; }
		[Required]
		public string NewPassword { get; set; }

		public string ConfirmPassword { get; set; } = string.Empty;
	}
}
