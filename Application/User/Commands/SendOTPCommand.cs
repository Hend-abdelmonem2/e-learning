using Contract.User.Response;
using DomainShared.Enums;
using FluentResults;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.User.Commands
{
	public sealed class SendOTPCommand : IRequest<Result<OTPResponse>>
	{
		public SendOTPCommand(string email, purpose purpose)
		{
			Email = email;
			Purpose = purpose;
		}
		[EmailAddress]
		public string Email { get; set; } = string.Empty;
		public purpose Purpose { get; set; }  
	}
}
