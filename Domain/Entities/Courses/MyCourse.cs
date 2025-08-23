using Domain.Entities.User;
using DomainShared.Courses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Courses
{
    public class MyCourse : EntityBase
    {
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [Required]
        public MyCourseStatus Status { get; set; } // Changed to Enum

        public float ProgressPercentage { get; set; } = 0;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public AppUser User { get; set; } = null!;
        public Course Course { get; set; } = null!;

        public MyCourse() : base() { }
        public MyCourse(Guid id) : base(id) { }
    }
}
