using Application.User.Commands;
using FluentValidation;

namespace Application.User.Validators
{
	public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
		{
			public RefreshTokenCommandValidator()
			{
				RuleFor(x => x.RefreshToken)
					.NotEmpty().WithMessage("Refresh token is required.")
					.MinimumLength(20).WithMessage("Refresh token seems invalid.");
			}
		}
	}



