using Domain.Entities.Courses;
using Domain.Entities.User;
using DomainShared.Questions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Review
{
    public class Question : AggregateRoot
    {
        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [Required]
        public string QuestionText { get; set; } = null!;

        [Required]
        public QuestionStatus Status { get; set; } // Changed to Enum

        public string? InstructorResponse { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Course Course { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public Question() : base() { }
        public Question(Guid id) : base(id) { }
    }
}
