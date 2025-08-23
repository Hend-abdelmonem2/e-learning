using DomainShared.Enums;
using System.ComponentModel.DataAnnotations;

namespace Contract.User.Request
{
	public class SendOtpRequest
	{
		public string Email { get; set; }
		public purpose Purpose { get; set; } 
	}

}
