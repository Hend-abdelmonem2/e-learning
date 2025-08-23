using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Quizzes.Commands.Quizzes.QuizCategory
{
    public sealed class CreateQuizCategoryCommand : IRequest<Result<Domain.Entities.Quizzes.QuizCategory>>
    {
        public string Name { get; set; }
        public string? Description { get; set; }

        public CreateQuizCategoryCommand(string name, string? description = null)
        {
            Name = name;
            Description = description;
        }
    }
}
