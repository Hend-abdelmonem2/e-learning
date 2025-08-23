using Domain.Entities.Courses;
using Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User.Students
{
    public class StudentProgress : AggregateRoot
    {
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [ForeignKey("Chapter")]
        public Guid? ChapterId { get; set; }

        public float CompletionPercentage { get; set; } = 0;

        public DateTime? LastAccessed { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public AppUser User { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public Chapter? Chapter { get; set; }

        public StudentProgress() : base() { }
        public StudentProgress(Guid id) : base(id) { }
    }
}
