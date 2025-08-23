using Contract.QuizCategories.Request;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Quizzes;

namespace Application.Quizzes.Queres.Quizzes.QuizCategory
{
    public sealed class GetQuizCategoryQuery : IRequest<Domain.Entities.Quizzes.QuizCategory?>
    {
        public Guid Id { get; set; }

        public GetQuizCategoryQuery(Guid id)
        {
            Id = id;
        }

    }
}
