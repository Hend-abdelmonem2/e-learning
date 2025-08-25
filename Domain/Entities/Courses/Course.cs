using Domain.Entities.Quizzes;
using Domain.Entities.Reviews;
using Domain.Entities.Transactions;
using Domain.Entities.User;
using DomainShared.Courses;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Transaction = Domain.Entities.Transactions.Transaction;

namespace Domain.Entities.Courses
{
    public class Course : AggregateRoot
    {
        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [ForeignKey("Instructor")]
        public Guid InstructorId { get; set; }

        [Required]
        public CourseLevel Level { get; set; } // Changed to Enum

        public float TotalHours { get; set; }

        public string? VideoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public float Price { get; set; } = 0;

        // Navigation Properties
        public AppUser Instructor { get; set; } = null!;
        public ICollection<Chapter> Chapters { get; set; } = new List<Chapter>();
        public ICollection<MyCourse> MyCourses { get; set; } = new List<MyCourse>();
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
       

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<InstructorEarning> InstructorEarnings { get; set; } = new List<InstructorEarning>();

        private Course() : base() { }
        private Course(Guid id, Guid instructorId, string title, CourseLevel level, float price, string? description = null, float totalHours = 0, string? videoUrl = null) : base(id)
        {
            InstructorId = instructorId;
            Title = title;
            Level = level;
            Price = price;
            Description = description;
            TotalHours = totalHours;
            VideoUrl = videoUrl;
		}

		public static Course Create(Guid instructorId, string title, CourseLevel level, float price, string? description = null, float totalHours = 0, string? videoUrl = null)
		{
			var course = new Course(Guid.NewGuid(),instructorId, title, level, price, description, totalHours, videoUrl);
		
			return course;
		}
	
}
}
