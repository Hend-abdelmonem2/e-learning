using Application.User.Commands;
using FluentValidation;

namespace Application.User.Validators
{
	public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
		{
			public ResetPasswordCommandValidator()
			{
				RuleFor(x => x.Email)
					.NotEmpty().WithMessage("Email is required.")
					.EmailAddress().WithMessage("Invalid email format.");

				RuleFor(x => x.OTP)
					.NotEmpty().WithMessage("OTP is required.");

				RuleFor(x => x.NewPassword)
					.NotEmpty().WithMessage("New password is required.")
					.MinimumLength(10).WithMessage("New password must be at least 10 characters.")
					.Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{10,}$")
					.WithMessage("Password must contain uppercase, lowercase, digit, and special character.");

				RuleFor(x => x.ConfirmPassword)
					.NotEmpty().WithMessage("Confirm password is required.")
					.Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
			}
		}
	


}
