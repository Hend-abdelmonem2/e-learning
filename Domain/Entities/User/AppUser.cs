using Domain.Entities.User.Instructors;
using Microsoft.AspNetCore.Identity;
namespace Domain.Entities.User
{
	public class AppUser : IdentityUser<Guid>
	{
		public ICollection<EmailVerification> EmailVerifications { get; set; } = new List<EmailVerification>();
		public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ApplicationInstructor? ApplicationInstructor { get; set; }
    }

}
