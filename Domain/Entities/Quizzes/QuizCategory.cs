using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Quizzes
{
    public class QuizCategory : AggregateRoot
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

        private QuizCategory() : base() { }
        private QuizCategory(Guid id,string name,string? description) : base(id)
        {
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
		}
        public static QuizCategory Create(string name, string? description = null)
        {
            return new QuizCategory(Guid.NewGuid(), name, description);
		}


	}
}