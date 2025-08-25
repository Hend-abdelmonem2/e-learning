using Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations.Transactions
{
    public class InstructorEarningConfiguration : IEntityTypeConfiguration<InstructorEarning>
    {
        public void Configure(EntityTypeBuilder<InstructorEarning> builder)
        {
            
            builder.ToTable("InstructorEarnings");

            
            builder.HasKey(ie => ie.Id);

            
            builder.HasOne(ie => ie.Instructor)
                   .WithMany() 
                   .HasForeignKey(ie => ie.InstructorId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(ie => ie.Course)
                   .WithMany() 
                   .HasForeignKey(ie => ie.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.Property(ie => ie.EarningsAmount)
                   .IsRequired();

            builder.Property(ie => ie.PeriodStart)
                   .IsRequired(false);

            builder.Property(ie => ie.PeriodEnd)
                   .IsRequired(false);

            builder.Property(ie => ie.PaidOut)
                   .HasDefaultValue(false)
                   .IsRequired();

            builder.Property(ie => ie.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();
        }
    }


}
