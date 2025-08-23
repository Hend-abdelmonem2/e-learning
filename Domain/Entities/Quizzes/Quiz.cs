using Domain.Entities.Courses;
using Domain.Entities.User.Students;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Quizzes
{
    public class Quiz : AggregateRoot
    {
        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [ForeignKey("Chapter")]
        public Guid? ChapterId { get; set; }

        [ForeignKey("QuizCategory")]
        public Guid? CategoryId { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public DateTime? Deadline { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Course Course { get; set; } = null!;
        public Chapter? Chapter { get; set; }
        public QuizCategory? Category { get; set; }
        public ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
        public ICollection<StudentQuizAttempt> Attempts { get; set; } = new List<StudentQuizAttempt>();

        public Quiz() : base() { }
        public Quiz(Guid id) : base(id) { }
    }
}
