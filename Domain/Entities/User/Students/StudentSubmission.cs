using Domain.Entities.Quizzes;
using Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User.Students
{
    public class StudentSubmission : AggregateRoot
    {
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Assignment")]
        public Guid AssignmentId { get; set; }

        [Required]
        public string SubmissionUrl { get; set; } = null!;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public float? Grade { get; set; }

        public string? Feedback { get; set; }

        // Navigation Properties
        public AppUser User { get; set; } = null!;
        public Assignment Assignment { get; set; } = null!;

        public StudentSubmission() : base() { }
        public StudentSubmission(Guid id) : base(id) { }
    }
}
