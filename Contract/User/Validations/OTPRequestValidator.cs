namespace Contract.User.Validations
{
	using Contract.User.Request;
	using FluentValidation;

	public class OTPRequestValidator : AbstractValidator<SendOtpRequest>
	{
		public OTPRequestValidator()
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email is required.")
				.EmailAddress().WithMessage("Invalid email format.");

			RuleFor(x => x.Purpose)
				.IsInEnum().WithMessage("Invalid purpose specified. Allowed values are:  ForgotPassword, EmailConfirmation.");
		}
	}

}
