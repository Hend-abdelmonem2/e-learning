using Contract.User.Response;
using FluentResults;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public sealed class SendOTPCommand : IRequest<Result<OTPResponse>>
	{
		public SendOTPCommand(string email)
		{
			Email = email;
		}
		[EmailAddress]
		public string Email { get; set; } = string.Empty;
	}
}
