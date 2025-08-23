using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.Commands.Quizzes.QuizCategory
{
    public sealed class DeleteQuizCategoryCommand : IRequest
    {
        public Guid Id { get; set; }

        public DeleteQuizCategoryCommand(Guid id)
        {
            Id = id;
        }

    }
}
