using Contract.User.Response;
using FluentResults;
using MediatR;

namespace Application.User.Commands
{
	public sealed class RefreshTokenCommand : IRequest<Result<TokensDto>>
	{
		public RefreshTokenCommand(string refreshToken)
		{
			RefreshToken = refreshToken;
		}
		public string RefreshToken { get; set; }= string.Empty;

	}
}
