using Application.User.Commands;
using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.Validators
{
	public class VerifyOTPCommandValidator:AbstractValidator<VerifyOTPCommand>
	{
		public VerifyOTPCommandValidator()
		{
			RuleFor(x => x.OTP)
				.NotEmpty().WithMessage("OTP is required.")
				.Length(6).WithMessage("OTP must be exactly 6 characters long.")
				.Must(BeValidOTP).WithMessage("Invalid OTP format.");

			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email is required.")
				.EmailAddress().WithMessage("Email must be a valid email address.");

		}
		private bool BeValidOTP(string otp)
		{
			return otp.All(char.IsDigit); // Ensure OTP contains only digits
		}
	}
}
