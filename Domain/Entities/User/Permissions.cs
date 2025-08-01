
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.User
{
	public class Permission
	{
		[Key]
		public string Code { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
	}
}
