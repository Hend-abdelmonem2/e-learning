using Domain.Entities.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations.Courses
{
    public class MyCourseConfiguration
        : IEntityTypeConfiguration<MyCourse>
    {
        public void Configure(EntityTypeBuilder<MyCourse> builder)
        {
            builder.ToTable("MyCourses");
            
            builder.HasKey(mc => mc.Id);
            
            builder.Property(mc => mc.Status)
                   .IsRequired()
                   .HasConversion<int>(); 

            builder.Property(mc => mc.ProgressPercentage)
                   .HasDefaultValue(0);

            builder.Property(mc => mc.AddedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            
            //builder.HasOne(mc => mc.User)
            //       .WithMany(u => u.MyCourses)
            //       .HasForeignKey(mc => mc.UserId)
            //       .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(mc => mc.Course)
                   .WithMany(c => c.MyCourses)
                   .HasForeignKey(mc => mc.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasIndex(mc => new { mc.UserId, mc.CourseId })
                   .IsUnique();
        }
    }

}
