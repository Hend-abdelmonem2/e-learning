using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.User
{
	public class EmailVerification
	{
		[Key]
		public int Id { get; set; }

		[Required]
		[StringLength(20, ErrorMessage = "Verification code cannot be longer than 20 characters.")]
		public string Code { get; set; } = null!;

		[Required]
		public DateTime Expiration { get; set; }

		[Required]
		public bool IsUsed { get; set; }

		[Required]
		[ForeignKey("User")]
		public Guid UserId { get; set; } = Guid.Empty;

		[Required]
		public AppUser User { get; set; } = null!;
	}
}
