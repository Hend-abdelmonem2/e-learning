using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.User
{
	public class RefreshToken
	{
		[Key]
		public int Id { get; set; }

		[Required]
		[StringLength(256, ErrorMessage = "Token cannot be longer than 256 characters.")]
		public string Token { get; set; } = string.Empty;

		[Required]
		public DateTime Expires { get; set; }

		[Required]
		public DateTime Created { get; set; }

		[Required]
		public Guid UserId { get; set; }

		public bool IsRevoked { get; set; } = false;

		[Required]
		public AppUser User { get; set; }
	}
}
