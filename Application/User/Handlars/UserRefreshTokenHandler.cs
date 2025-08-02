using Application.User.Commands;
using Application.User.Queries;
using Application.User.Reposatories;
using Contract.User.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.User.Handlars
{
	public class UserRefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Result<TokensDto>>
	{

		private readonly IUserReposatory reposatory;

		public UserRefreshTokenHandler(IUserReposatory reposatory = null)
		{

			this.reposatory = reposatory;
		}

		public async Task<Result<TokensDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
		{


			if(request.RefreshToken is null || string.IsNullOrEmpty(request.RefreshToken))
			{

				return Result.Fail("Invailed Token ");
			}

			var result = await reposatory.RefreshToken(request.RefreshToken);
			if(result.IsFailed)
			{
			
				return Result.Fail(result.Errors);
			}

		
			return Result.Ok(result.Value);
		}
	}
}
