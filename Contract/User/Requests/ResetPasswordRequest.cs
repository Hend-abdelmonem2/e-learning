using System.ComponentModel.DataAnnotations;

namespace Contract.User.Request
{
	public sealed class ResetPasswordRequest
	{
		[Required]
		public string Email { get; set; } = string.Empty;
		[Required]
		public string OTP { get; set; }
		[Required]
		public string NewPassword { get; set; }

		public string ConfirmPassword { get; set;} = string.Empty;

	}
}
