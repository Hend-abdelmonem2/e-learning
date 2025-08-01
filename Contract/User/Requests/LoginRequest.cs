using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Contract.User.Request
{
	public sealed class LoginRequest
	{
		[EmailAddress]
		public string Email { get; set; } = string.Empty;
		[PasswordPropertyText]
		public string Password { get; set; } = string.Empty;
	}
}
