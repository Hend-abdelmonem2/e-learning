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
    public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        public void Configure(EntityTypeBuilder<Certificate> builder)
        {
            
            builder.ToTable("Certificates");

            
            builder.HasKey(c => c.Id);

            
            builder.HasOne(c => c.User)
                   .WithMany() 
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(c => c.Course)
                   .WithMany() 
                   .HasForeignKey(c => c.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.Property(c => c.Status)
                   .IsRequired();

            builder.Property(c => c.CertificateCode)
                   .HasMaxLength(100) 
                   .IsRequired(false);

            builder.Property(c => c.IssueDate)
                   .IsRequired(false);

            builder.Property(c => c.RejectionReason)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();
        }
    }
}
