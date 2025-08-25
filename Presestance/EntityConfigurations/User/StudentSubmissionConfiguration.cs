using Domain.Entities.User.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations.User
{
    public class StudentSubmissionConfiguration : IEntityTypeConfiguration<StudentSubmission>
    {
        public void Configure(EntityTypeBuilder<StudentSubmission> builder)
        {
            
            builder.ToTable("StudentSubmissions");

            
            builder.HasKey(ss => ss.Id);

            
            builder.HasOne(ss => ss.User)
                   .WithMany() 
                   .HasForeignKey(ss => ss.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(ss => ss.Assignment)
                   .WithMany() 
                   .HasForeignKey(ss => ss.AssignmentId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.Property(ss => ss.SubmissionUrl)
                   .IsRequired()
                   .HasMaxLength(500); 

            builder.Property(ss => ss.SubmittedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();

            builder.Property(ss => ss.Grade)
                   .IsRequired(false);

            builder.Property(ss => ss.Feedback)
                   .IsRequired(false)
                   .HasMaxLength(2000); 
        }
    }

}
