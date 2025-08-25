using Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations.User
{
	public class BlacklistConfigurations : IEntityTypeConfiguration<BlacklistEntry>
	{
		public void Configure(EntityTypeBuilder<BlacklistEntry> builder)
		{
			builder.HasIndex(x => x.Ip);

		}
	}
}
