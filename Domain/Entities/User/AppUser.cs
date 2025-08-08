using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User
{
	public class AppUser : IdentityUser<Guid>
	{
		public ICollection<EmailVerification> EmailVerifications { get; set; } = new List<EmailVerification>();
		public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
	}

}
