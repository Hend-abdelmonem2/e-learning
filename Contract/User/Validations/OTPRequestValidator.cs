namespace Contract.User.Validations
{
	using Contract.User.Request;
	using FluentValidation;

	public class OTPRequestValidator : AbstractValidator<OTPRequest>
	{
		public OTPRequestValidator()
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email is required.")
				.EmailAddress().WithMessage("Invalid email format.");
		}
	}

}
