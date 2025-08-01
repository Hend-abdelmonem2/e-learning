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
		private readonly ILogger<UserRefreshTokenHandler> logger;
		private readonly IUserReposatory reposatory;

		public UserRefreshTokenHandler(ILogger<UserRefreshTokenHandler> logger, IUserReposatory reposatory = null)
		{
			this.logger = logger;
			this.reposatory = reposatory;
		}

		public async Task<Result<TokensDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
		{
			logger.LogInformation($"Handler user Refresh token : {request.RefreshToken}");

			if(request.RefreshToken is null || string.IsNullOrEmpty(request.RefreshToken))
			{
				logger.LogWarning("Token is null or Empty ");
				return Result.Fail("Invailed Token ");
			}

			var result = await reposatory.RefreshToken(request.RefreshToken);
			if(result.IsFailed)
			{
				logger.LogError("User Refresh Token failed with errors: {@Errors}", result.Errors);
				return Result.Fail(result.Errors);
			}

			logger.LogInformation("User Refresh Token completed successfully for refreshToken: {RefreshToken}", request.RefreshToken);
			return Result.Ok(result.Value);
		}
	}
}
