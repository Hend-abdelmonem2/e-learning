using Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations.User
{
	public class EmailVerificationConfiguration : IEntityTypeConfiguration<EmailVerification>
		{
			public void Configure(EntityTypeBuilder<EmailVerification> builder)
			{
				builder.HasKey(e => e.Id);

				builder.Property(e => e.Code)
					.IsRequired()
					.HasMaxLength(6);

				builder.Property(e => e.Expiration)
					.IsRequired();

				builder.Property(e => e.IsUsed)
					.IsRequired();

			builder.HasQueryFilter(e => !e.IsUsed);

			builder.Property(e => e.UserId)
					.IsRequired();

				builder.HasOne(e => e.User)
					.WithMany(u => u.EmailVerifications)
					.HasForeignKey(e => e.UserId)
					.OnDelete(DeleteBehavior.Cascade);
			}
		}
	

}
