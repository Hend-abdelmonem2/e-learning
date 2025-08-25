using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Quizzes
{
    public class QuizOption : EntityBase
    {
         
        [ForeignKey("QuizQuestion")]
        public Guid QuizQuestionId { get; set; }

        [Required]
        public string OptionText { get; set; } = null!;

        public bool IsCorrect { get; set; } = false;

        // Navigation Property
        public QuizQuestion QuizQuestion { get; set; } = null!;
    }

}
