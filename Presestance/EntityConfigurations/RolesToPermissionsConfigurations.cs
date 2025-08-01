using Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations
{
	public class RolesToPermissionsConfigurations : IEntityTypeConfiguration<RolesToPermissions>
	{
		public void Configure(EntityTypeBuilder<RolesToPermissions> builder)
		{
			builder.HasKey(x =>new {x.RoleCode,x.PermissionCode});
		}
	}
}
