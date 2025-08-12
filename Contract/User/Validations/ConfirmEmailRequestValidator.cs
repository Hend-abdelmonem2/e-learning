namespace Contract.User.Validations
{
	using Contract.User.Request;
	using FluentValidation;

	public class ConfirmEmailRequestValidator : AbstractValidator<ConfirmEmailRequest>
	{
		public ConfirmEmailRequestValidator()
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email is required.")
				.EmailAddress().WithMessage("Invalid email format.");

			RuleFor(x => x.OTP)
				.NotEmpty().WithMessage("OTP is required.");
		}
	}

}
