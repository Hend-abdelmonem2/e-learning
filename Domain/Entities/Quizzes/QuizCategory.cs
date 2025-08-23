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

        public QuizCategory() : base() { }
        public QuizCategory(Guid id) : base(id) { }

    }
}