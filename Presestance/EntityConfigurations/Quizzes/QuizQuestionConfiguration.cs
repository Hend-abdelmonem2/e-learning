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
    public class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
    {
        public void Configure(EntityTypeBuilder<QuizQuestion> builder)
        {
            builder.ToTable("QuizQuestions");

            builder.HasKey(q => q.Id);

            builder.Property(q => q.QuestionText)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(q => q.Type)
                   .IsRequired();

            builder.Property(q => q.CorrectAnswer)
                   .HasMaxLength(300);

            builder.Property(q => q.Points)
                   .HasDefaultValue(1);

            builder.Property(q => q.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            // Relationships
            builder.HasOne(q => q.Quiz)
                   .WithMany(z => z.Questions)
                   .HasForeignKey(q => q.QuizId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(q => q.Options)
                   .WithOne(o => o.QuizQuestion)
                   .HasForeignKey(o => o.QuizQuestionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}


