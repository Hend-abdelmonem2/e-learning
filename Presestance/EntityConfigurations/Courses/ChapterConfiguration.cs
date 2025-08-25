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
    public class ChapterConfiguration : IEntityTypeConfiguration<Chapter>
    {
        public void Configure(EntityTypeBuilder<Chapter> builder)
        {
           
            builder.ToTable("Chapters");

            builder.HasKey(c => c.Id);
            
            builder.HasOne(c => c.Course)
                   .WithMany(c => c.Chapters) 
                   .HasForeignKey(c => c.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Assignments)
                   .WithOne(a => a.Chapter)
                   .HasForeignKey(a => a.ChapterId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Quizzes)
                   .WithOne(q => q.Chapter)
                   .HasForeignKey(q => q.ChapterId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(c => c.StudentProgresses)
                   .WithOne(sp => sp.Chapter)
                   .HasForeignKey(sp => sp.ChapterId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.Property(c => c.Title)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(c => c.Description)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.Property(c => c.OrderNumber)
                   .IsRequired();

            builder.Property(c => c.Content)
                   .IsRequired(false);

            builder.Property(c => c.VideoUrl)
                   .HasMaxLength(500)
                   .IsRequired(false);

            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();
        }
    }

}
