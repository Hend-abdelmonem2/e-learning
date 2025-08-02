using Application.User.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.Validators
{
	public class LoginCommandValidator : AbstractValidator<LoginCommand>
	{
		public LoginCommandValidator()
		{
			RuleFor(x => x.Email).NotEmpty().EmailAddress();
			RuleFor(x => x.Email).Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
				.WithMessage("Email must be a valid email address.");
			RuleFor(x => x.Password).NotEmpty().MinimumLength(10);
			RuleFor(x => x.Password).Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{10,}$")
				.WithMessage("Password must be at least 10 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

		}
	}

}
