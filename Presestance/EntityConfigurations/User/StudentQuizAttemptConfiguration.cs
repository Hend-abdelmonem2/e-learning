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
    public  class StudentQuizAttemptConfiguration : IEntityTypeConfiguration<StudentQuizAttempt>
    {
        public void Configure(EntityTypeBuilder<StudentQuizAttempt> builder)
        {
           
            builder.ToTable("StudentQuizAttempts");

            
            builder.HasKey(sqa => sqa.Id);

            
            builder.HasOne(sqa => sqa.User)
                   .WithMany() 
                   .HasForeignKey(sqa => sqa.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(sqa => sqa.Quiz)
                   .WithMany() 
                   .HasForeignKey(sqa => sqa.QuizId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.Property(sqa => sqa.Score)
                   .IsRequired(false);

            builder.Property(sqa => sqa.AttemptedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();

            builder.Property(sqa => sqa.CompletedAt)
                   .IsRequired(false);
        }
    }
}
