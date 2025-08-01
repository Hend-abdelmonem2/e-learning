using Domain.Entities.User;
namespace Infrastructure.JwtToken
{
	public interface ITokenService
	{
		Task<string> CreateAccessToken(AppUser user);
		Task<string> GenerateRefreshToken();
	}
}
