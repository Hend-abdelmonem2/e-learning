using Application.User.Commands;
using FluentValidation;

namespace Application.User.Validators
{
	public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
	{
		public RegisterCommandValidator()
		{
			RuleFor(x => x.Username)
				.NotEmpty().WithMessage("Username is required.")
				.MinimumLength(3).WithMessage("Username must be at least 3 characters long.")
				.MaximumLength(50).WithMessage("Username must not exceed 50 characters.");


			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email is required.")
				.EmailAddress().WithMessage("Email must be a valid email address.");
		

			RuleFor(x => x.Password)
				.NotEmpty().WithMessage("Password is required.")
				.MinimumLength(10).WithMessage("Password must be at least 10 characters long.")
				.Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{10,}$")
				.WithMessage("Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");
		}
	}
}

