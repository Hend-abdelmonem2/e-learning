using Domain.Entities.User.Instructors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations.Instructors
{
    public class ApplicationInstructorConfiguration : IEntityTypeConfiguration<ApplicationInstructor>
    {
        public void Configure(EntityTypeBuilder<ApplicationInstructor> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FirstName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.LastName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(x => x.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(x => x.NationalNumber)
                   .IsRequired()
                   .HasMaxLength(14);

            builder.Property(x => x.Experience)
                   .HasMaxLength(500);

            
            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasConversion<string>(); 

            
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(x => x.AppUser)
                   .WithMany()
                   .HasForeignKey(x => x.AppUserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
