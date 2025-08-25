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
    internal class QuizConfiguration : IEntityTypeConfiguration<Quiz>
    {
        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            builder.ToTable("Quizzes");

            builder.HasKey(q => q.Id);

            builder.Property(q => q.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(q => q.CreatedAt)
                   .IsRequired();

            builder.Property(q => q.Deadline)
                   .IsRequired(false);

            builder.HasOne(q => q.Course)
                   .WithMany(c => c.Quizzes)
                   .HasForeignKey(q => q.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);

            
            builder.HasOne(q => q.Chapter)
                   .WithMany(ch => ch.Quizzes)
                   .HasForeignKey(q => q.ChapterId)
                   .OnDelete(DeleteBehavior.SetNull);

            
            builder.HasOne(q => q.Category)
                   .WithMany(cat => cat.Quizzes)
                   .HasForeignKey(q => q.CategoryId)
                   .OnDelete(DeleteBehavior.SetNull);

            
            builder.HasMany(q => q.Questions)
                   .WithOne(qq => qq.Quiz)
                   .HasForeignKey(qq => qq.QuizId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasMany(q => q.Attempts)
                   .WithOne(a => a.Quiz)
                   .HasForeignKey(a => a.QuizId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
