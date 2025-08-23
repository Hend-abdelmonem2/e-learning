namespace Contract.User.Validations
{
	using Contract.User.Request;
	using FluentValidation;

	public class AddRoleToUserRequestValidator : AbstractValidator<AddRoleToUserRequest>
	{
		public AddRoleToUserRequestValidator()
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email is required.")
				.EmailAddress().WithMessage("Invalid email format.");

			RuleFor(x => x.Role)
				.IsInEnum().WithMessage("Invalid role selected.");
		}
	}

}
