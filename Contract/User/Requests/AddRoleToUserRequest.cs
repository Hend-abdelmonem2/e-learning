using DomainShared.Enums;
using System.ComponentModel.DataAnnotations;

namespace Contract.User.Request
{
	public sealed class AddRoleToUserRequest 
	{
		[Required]
		public string Email { get; set; } = string.Empty;
		[Required]
		public UserRoles Role { get; set; }
	}
}
