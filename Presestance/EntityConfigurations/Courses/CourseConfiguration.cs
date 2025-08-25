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
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            
            builder.ToTable("Courses");

            
            builder.HasKey(c => c.Id);

            
            builder.Property(c => c.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            
            builder.Property(c => c.Description)
                   .HasMaxLength(2000);

            
            builder.Property(c => c.Level)
                   .IsRequired();

            builder.Property(c => c.Price)
                   .HasColumnType("decimal(18,2)")
                   .HasDefaultValue(0);

            builder.Property(c => c.TotalHours)
                   .HasDefaultValue(0);

            builder.Property(c => c.VideoUrl)
                   .HasMaxLength(500);

            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(c => c.Instructor)
                   .WithMany() 
                   .HasForeignKey(c => c.InstructorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Chapters)
                   .WithOne(ch => ch.Course)
                   .HasForeignKey(ch => ch.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.MyCourses)
                   .WithOne(mc => mc.Course)
                   .HasForeignKey(mc => mc.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Assignments)
                   .WithOne(a => a.Course)
                   .HasForeignKey(a => a.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Quizzes)
                   .WithOne(q => q.Course)
                   .HasForeignKey(q => q.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Questions)
                   .WithOne(qn => qn.Course)
                   .HasForeignKey(qn => qn.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Certificates)
                   .WithOne(cert => cert.Course)
                   .HasForeignKey(cert => cert.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Reviews)
                   .WithOne(r => r.Course)
                   .HasForeignKey(r => r.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Transactions)
                   .WithOne(t => t.Course)
                   .HasForeignKey(t => t.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.InstructorEarnings)
                   .WithOne(ie => ie.Course)
                   .HasForeignKey(ie => ie.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
