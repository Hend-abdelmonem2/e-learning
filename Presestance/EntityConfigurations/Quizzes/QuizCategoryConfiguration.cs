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
  public class QuizCategoryConfiguration : IEntityTypeConfiguration<QuizCategory>
    {
        public void Configure(EntityTypeBuilder<QuizCategory> builder)
        {
            builder.ToTable("QuizCategories");

            builder.HasKey(qc => qc.Id);

            builder.Property(qc => qc.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(qc => qc.Description)
                   .HasMaxLength(500);

            builder.Property(qc => qc.CreatedAt)
                   .IsRequired();

            builder.HasMany(qc => qc.Quizzes)
                   .WithOne(q => q.Category)
                   .HasForeignKey(q => q.CategoryId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
