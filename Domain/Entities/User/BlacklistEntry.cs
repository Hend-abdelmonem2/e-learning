using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.User
{
	public class BlacklistEntry
	{
		[Key]
		public Guid Id { get; set; }

		[Required]
		[StringLength(45, ErrorMessage = "IP address cannot be longer than 45 characters.")] // IPv6 max length
		public string Ip { get; set; }

		[Required]
		[StringLength(256, ErrorMessage = "Reason cannot be longer than 256 characters.")]
		public string Reason { get; set; }

		public DateTime? ExpireAt { get; set; }
	}
}
