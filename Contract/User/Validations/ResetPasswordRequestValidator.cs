namespace Contract.User.Validations
{
	using Contract.User.Request;
	using FluentValidation;

	public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
	{
		public ResetPasswordRequestValidator()
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email is required.")
				.EmailAddress().WithMessage("Invalid email format.");

			RuleFor(x => x.OTP)
				.NotEmpty().WithMessage("OTP is required.");

			RuleFor(x => x.NewPassword)
				.NotEmpty().WithMessage("New password is required.")
				.MinimumLength(10).WithMessage("Password must be at least 10 characters.");

			RuleFor(x => x.ConfirmPassword)
				.Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
		}
	}

}
