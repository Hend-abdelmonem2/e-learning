using Application.User.Commands;
using FluentValidation;
namespace Application.User.Validators
{
	public class LoginCommandValidator : AbstractValidator<LoginCommand>
	{
		public LoginCommandValidator()
		{
			RuleFor(x => x.Email)
		.NotEmpty().WithMessage("Email is required.")
		.EmailAddress().WithMessage("Email must be a valid email address.");


			RuleFor(x => x.Password).NotEmpty().MinimumLength(10);
			RuleFor(x => x.Password).Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{10,}$")
				.WithMessage("Password must be at least 10 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

		}
	}
	

}



