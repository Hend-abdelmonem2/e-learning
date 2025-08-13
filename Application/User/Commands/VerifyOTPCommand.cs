using Contract.User.Response;
using FluentResults;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public sealed class VerifyOTPCommand : IRequest<Result<OTPResponse>>
	{
		public VerifyOTPCommand( string email,string otp)
		{
			Email = email;

			OTP = otp;
		}
		
		[Required]
		public string OTP { get; set; } = string.Empty;
		[EmailAddress]
		[Required]
		public string Email { get; set; } = string.Empty;
	}
}
