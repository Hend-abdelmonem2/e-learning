namespace Contract.User.Validations
{
	using Contract.User.Request;
	using FluentValidation;

	public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
	{
		public ChangePasswordRequestValidator()
		{
			RuleFor(x => x.CurrentPassword)
				.NotEmpty().WithMessage("Current password is required.");

			RuleFor(x => x.NewPassword)
				.NotEmpty().WithMessage("New password is required.")
				.MinimumLength(10).WithMessage("Password must be at least 10 characters.");
		}
	}

}
