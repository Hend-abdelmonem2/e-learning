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
    public class Assignment : AggregateRoot
    {
        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [ForeignKey("Chapter")]
        public Guid? ChapterId { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? FileUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? Deadline { get; set; }

        // Navigation Properties
        public Course Course { get; set; } = null!;
        public Chapter? Chapter { get; set; }
        public ICollection<StudentSubmission> Submissions { get; set; } = new List<StudentSubmission>();

        public Assignment() : base() { }
        public Assignment(Guid id) : base(id) { }
    }
}
