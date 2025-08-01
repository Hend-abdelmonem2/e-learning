using FluentResults;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public sealed class ChangePasswordCommand:IRequest<Result> 
	{
		public ChangePasswordCommand(string currentPassword, string newPassword)
		{
			CurrentPassword = currentPassword;
			NewPassword = newPassword;
		}

		[Required]
		public string CurrentPassword { get; set; } = string.Empty;
		[Required]
		public string NewPassword { get; set; } = string.Empty;
	}
}
