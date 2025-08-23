using Domain.Entities.Quizzes;
using Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User.Students
{
    public class StudentQuizAttempt : AggregateRoot
    {
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Quiz")]
        public Guid QuizId { get; set; }

        public float? Score { get; set; }

        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }

        // Navigation Properties
        public AppUser User { get; set; } = null!;
        public Quiz Quiz { get; set; } = null!;

        public StudentQuizAttempt() : base() { }
        public StudentQuizAttempt(Guid id) : base(id) { }
    }
}
