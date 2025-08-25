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
	public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
	{
		public void Configure(EntityTypeBuilder<RefreshToken> builder)
		{
			builder.HasKey(r => r.Id);

			builder.Property(r => r.Token)
				.IsRequired()
				.HasMaxLength(500); 

			builder.Property(r => r.Created)
				.IsRequired();

			builder.Property(r => r.Expires)
				.IsRequired();

			builder.Property(r => r.IsRevoked)
				.IsRequired();

			builder.Property(r => r.UserId)
				.IsRequired();

			builder.HasOne(r => r.User)
				.WithMany(u => u.RefreshTokens) 
				.HasForeignKey(r => r.UserId)
				.OnDelete(DeleteBehavior.Cascade);
		}
	}
	

}
