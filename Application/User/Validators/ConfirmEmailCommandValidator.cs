using Application.User.Commands;
using FluentValidation;

namespace Application.User.Validators
{
	public class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
		{
			public ConfirmEmailCommandValidator()
			{
				RuleFor(x => x.Email)
					.NotEmpty().WithMessage("Email is required.")
					.EmailAddress().WithMessage("Invalid email format.");

				RuleFor(x => x.OTP)
					.NotEmpty().WithMessage("OTP is required.")
					.Length(4, 10).WithMessage("OTP must be between 4 and 10 characters.");
			}
		}
	

}



