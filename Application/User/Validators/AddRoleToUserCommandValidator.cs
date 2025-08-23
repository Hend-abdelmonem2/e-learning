using Application.User.Commands;
using FluentValidation;

namespace Application.User.Validators
{
	public class AddRoleToUserCommandValidator : AbstractValidator<AddRoleToUserCommand>
		{
			public AddRoleToUserCommandValidator()
			{
				RuleFor(x => x.Email)
					.NotEmpty().WithMessage("Email is required.")
					.EmailAddress().WithMessage("Invalid email format.");

				RuleFor(x => x.Role)
					.IsInEnum().WithMessage("Invalid user role selected.");
			}
		}
	

}



