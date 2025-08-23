using Domain.Entities.Quizzes.ValueObjects;
using DomainShared.Quiz;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Quizzes
{
    public class QuizQuestion : EntityBase
    {
        [ForeignKey("Quiz")]
        public Guid QuizId { get; set; }

        [Required]
        public string QuestionText { get; set; } = null!;

        [Required]
        public QuizQuestionType Type { get; set; }

        public string? CorrectAnswer { get; set; }

        public int Points { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Quiz Quiz { get; set; } = null!;
        public ICollection<QuizOption> Options { get; set; } = new List<QuizOption>();

        public QuizQuestion() : base() { }
        public QuizQuestion(Guid id) : base(id) { }
    }
}
