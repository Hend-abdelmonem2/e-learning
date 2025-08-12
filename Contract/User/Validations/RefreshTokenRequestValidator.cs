namespace Contract.User.Validations
{
	using Contract.User.Request;
	using FluentValidation;

	public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
	{
		public RefreshTokenRequestValidator()
		{
			RuleFor(x => x.RefreshToken)
				.NotEmpty().WithMessage("Refresh token is required.");
		}
	}

}
