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
				.EmailAddress().WithMessage("Invalid email format.");

			RuleFor(x => x.Purpose)
				.IsInEnum().WithMessage("Invalid purpose specified. Allowed values are: ForgotPassword, EmailConfirmation.");


		}
		}
	



}
