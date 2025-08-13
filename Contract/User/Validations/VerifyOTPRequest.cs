using Contract.User.Request;
using FluentValidation;

namespace Contract.User.Validations
{
	public sealed class VerifyOTPRequestValidator : AbstractValidator<VerifiyOTPRequest>
	{
		public VerifyOTPRequestValidator()
		{
			RuleFor(x => x.otp)
				.NotEmpty().WithMessage("OTP is required.")
				.Length(6).WithMessage("OTP must be exactly 6 characters long.")
				.Must(BeValidOTP).WithMessage("Invalid OTP format.");

			RuleFor(x => x.email)
			.NotEmpty().WithMessage("Email is required.")
			.EmailAddress().WithMessage("Email must be a valid email address.");
		}

		private bool BeValidOTP(string arg)
		{
			return arg.All(char.IsDigit); // Ensure OTP contains only digits
		}
	}
}
