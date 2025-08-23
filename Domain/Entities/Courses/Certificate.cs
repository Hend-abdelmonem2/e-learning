using Domain.Entities.User;
using DomainShared.Certification;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Courses
{
    public class Certificate : EntityBase
    {
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        [Required]
        public CertificateStatus Status { get; set; } 

        public string? CertificateCode { get; set; }

        public DateTime? IssueDate { get; set; }

        public string? RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public AppUser User { get; set; } = null!;
        public Course Course { get; set; } = null!;

        public Certificate() : base() { }
        public Certificate(Guid id) : base(id) { }
    }
}
