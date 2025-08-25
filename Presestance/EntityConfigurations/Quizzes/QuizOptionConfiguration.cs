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
  public class QuizOptionConfiguration: IEntityTypeConfiguration<QuizOption>
    {
        public void Configure(EntityTypeBuilder<QuizOption> builder)
        {
            
            builder.ToTable("QuizOptions");

            builder.HasKey(o => o.Id);

            
            builder.Property(o => o.OptionText)
                   .IsRequired()
                   .HasMaxLength(300);

            builder.Property(o => o.IsCorrect)
                   .HasDefaultValue(false);

            builder.HasOne(o => o.QuizQuestion)
                   .WithMany(q => q.Options)
                   .HasForeignKey(o => o.QuizQuestionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
