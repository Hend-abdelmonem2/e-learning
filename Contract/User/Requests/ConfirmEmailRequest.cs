namespace Contract.User.Request
{
	public class ConfirmEmailRequest
	{
		public string Email { get; set; }
		public string OTP { get; set; }
	}

}
