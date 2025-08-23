using Application.User.Commands;
using FluentValidation;

namespace Application.User.Validators
{
	public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
		{
			public ChangePasswordCommandValidator()
			{
				RuleFor(x => x.CurrentPassword)
					.NotEmpty().WithMessage("Current password is required.");

				RuleFor(x => x.NewPassword)
					.NotEmpty().WithMessage("New password is required.")
					.MinimumLength(10).WithMessage("New password must be at least 10 characters.")
					.Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{10,}$")
					.WithMessage("Password must contain uppercase, lowercase, digit, and special character.");
			}
		}
	


}



