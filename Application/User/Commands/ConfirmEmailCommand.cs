using Contract.User.Response;
using FluentResults;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public class ConfirmEmailCommand:IRequest<Result<OTPResponse>>
	{
		public ConfirmEmailCommand(string email, string otp)
		{
			Email = email;
			OTP = otp;
		}
		[EmailAddress]
		public string Email { get; set; } = string.Empty;
		public string OTP { get; set; } = string.Empty;
	}

}
