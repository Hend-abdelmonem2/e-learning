using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Quizzes
{
    public class QuizOption : AggregateRoot
    {
        [ForeignKey("QuizQuestion")]
        public Guid QuizQuestionId { get; set; }

        [Required]
        public string OptionText { get; set; } = null!;

        public bool IsCorrect { get; set; } = false;

        // Navigation Properties
        public QuizQuestion QuizQuestion { get; set; } = null!;

        public QuizOption() : base() { }
        public QuizOption(Guid id) : base(id) { }
    }
}
