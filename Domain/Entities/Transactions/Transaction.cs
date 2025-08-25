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

        private Transaction() : base() { }

		private Transaction(Guid id,Guid userId, 
            string? description, float amount, TransactionType type, Guid? courseId, 
            TransactionStatus status, float balanceAfter, float discount) : base(id)
		{
			UserId = userId;
			TransactionDate = DateTime.UtcNow;
			Description = description;
			Amount = amount;
			Type = type;
			CourseId = courseId;
			Status = status;
			BalanceAfter = balanceAfter;
			Discount = discount;
		}
        public static Transaction Create(Guid userId, 
            string? description, float amount, TransactionType type, Guid? courseId, 
            TransactionStatus status, float balanceAfter, float discount = 0)
        {
            return new Transaction(Guid.NewGuid(), userId, description, amount, type, courseId, status, balanceAfter, discount);
		}

	}
}
