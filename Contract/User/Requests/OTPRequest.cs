using System.ComponentModel.DataAnnotations;

namespace Contract.User.Request
{
	public sealed class OTPRequest
	{
		[Required]
		public string Email { get; set; } = string.Empty;
	}

}
