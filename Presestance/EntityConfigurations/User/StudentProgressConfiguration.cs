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
    public  class StudentProgressConfiguration : IEntityTypeConfiguration<StudentProgress>
    {
        public void Configure(EntityTypeBuilder<StudentProgress> builder)
        {
            
            builder.ToTable("StudentProgresses");

           
            builder.HasKey(sp => sp.Id);

            
            builder.HasOne(sp => sp.User)
                   .WithMany() 
                   .HasForeignKey(sp => sp.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(sp => sp.Course)
                   .WithMany() 
                   .HasForeignKey(sp => sp.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);

            
            builder.HasOne(sp => sp.Chapter)
                   .WithMany() 
                   .HasForeignKey(sp => sp.ChapterId)
                   .OnDelete(DeleteBehavior.SetNull);

           
            builder.Property(sp => sp.CompletionPercentage)
                   .HasDefaultValue(0)
                   .IsRequired();

            builder.Property(sp => sp.LastAccessed)
                   .IsRequired(false);

            builder.Property(sp => sp.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();
        }
    }

    }
