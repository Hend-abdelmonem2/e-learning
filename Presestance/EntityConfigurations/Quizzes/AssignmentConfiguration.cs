using Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations.Quizzes
{
    public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
            
            builder.ToTable("Assignments");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(a => a.Description)
                   .HasMaxLength(2000); 

            builder.Property(a => a.FileUrl)
                   .HasMaxLength(500);

            builder.Property(a => a.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");


            builder.HasOne(a => a.Course)
        .WithMany(c => c.Assignments)
        .HasForeignKey(a => a.CourseId)
        .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Chapter)
                   .WithMany(ch => ch.Assignments) 
                   .HasForeignKey(a => a.ChapterId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(a => a.Submissions)
                   .WithOne(s => s.Assignment) 
                   .HasForeignKey(s => s.AssignmentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
