using Domain.Entities.Reviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations.Reviews
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            
            builder.ToTable("Questions");

            
            builder.HasKey(q => q.Id);

            
            builder.HasOne(q => q.Course)
                   .WithMany() 
                   .HasForeignKey(q => q.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(q => q.User)
                   .WithMany() 
                   .HasForeignKey(q => q.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.Property(q => q.QuestionText)
                   .IsRequired()
                   .HasMaxLength(2000); 

            builder.Property(q => q.Status)
                   .IsRequired();

            builder.Property(q => q.InstructorResponse)
                   .IsRequired(false)
                   .HasMaxLength(2000); 

            builder.Property(q => q.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();
        }
    }

}
