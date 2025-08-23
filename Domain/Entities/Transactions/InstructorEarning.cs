using Domain.Entities.Courses;
using Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Transactions
{
    public class InstructorEarning : AggregateRoot
    {
        [ForeignKey("Instructor")]
        public Guid InstructorId { get; set; }

        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [Required]
        public float EarningsAmount { get; set; }

        public DateTime? PeriodStart { get; set; }

        public DateTime? PeriodEnd { get; set; }

        public bool PaidOut { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public AppUser Instructor { get; set; } = null!;
        public Course Course { get; set; } = null!;

        public InstructorEarning() : base() { }
        public InstructorEarning(Guid id) : base(id) { }
    }
}
