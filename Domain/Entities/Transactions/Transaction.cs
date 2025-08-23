using Domain.Entities.Courses;
using Domain.Entities.User;
using DomainShared.Transaction;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Transactions
{
    public class Transaction : AggregateRoot
    {
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public string? Description { get; set; }

        [Required]
        public float Amount { get; set; }

        [Required]
        public TransactionType Type { get; set; } // Changed to Enum

        [ForeignKey("Course")]
        public Guid? CourseId { get; set; }

        [Required]
        public TransactionStatus Status { get; set; } // Changed to Enum

        [Required]
        public float BalanceAfter { get; set; }

        public float Discount { get; set; } = 0;

        // Navigation Properties
        public AppUser User { get; set; } = null!;
        public Course? Course { get; set; }

        public Transaction() : base() { }
        public Transaction(Guid id) : base(id) { }
    }
}
