using Domain.Entities.Quizzes;
using Domain.Entities.User.Students;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Courses
{
    public class Chapter : AggregateRoot
    {
        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public int OrderNumber { get; set; }

        public string? Content { get; set; }

        public string? VideoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Course Course { get; set; } = null!;
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public ICollection<StudentProgress> StudentProgresses { get; set; } = new List<StudentProgress>();

        public Chapter() : base() { }
        public Chapter(Guid id) : base(id) { }
    }
}
