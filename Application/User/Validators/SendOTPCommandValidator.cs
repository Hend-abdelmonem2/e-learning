using Application.User.Commands;
using FluentValidation;

namespace Application.User.Validators
{
	public class SendOTPCommandValidator : AbstractValidator<SendOTPCommand>
		{
			public SendOTPCommandValidator()
			{
				RuleFor(x => x.Email)
					.NotEmpty().WithMessage("Email is required.")
					.EmailAddress().WithMessage("Invalid email format.")
					.Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
					.WithMessage("Email format is invalid.");
			}
		}
	



}
