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
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            
            builder.ToTable("Transactions");

            
            builder.HasKey(t => t.Id);

            
            builder.HasOne(t => t.User)
                   .WithMany() 
                   .HasForeignKey(t => t.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(t => t.Course)
                   .WithMany() 
                   .HasForeignKey(t => t.CourseId)
                   .OnDelete(DeleteBehavior.SetNull);

            
            builder.Property(t => t.TransactionDate)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();

            builder.Property(t => t.Description)
                   .HasMaxLength(1000) 
                   .IsRequired(false);

            builder.Property(t => t.Amount)
                   .IsRequired();

            builder.Property(t => t.Type)
                   .IsRequired();

            builder.Property(t => t.Status)
                   .IsRequired();

            builder.Property(t => t.BalanceAfter)
                   .IsRequired();

            builder.Property(t => t.Discount)
                   .HasDefaultValue(0)
                   .IsRequired();
        }
    }

}
