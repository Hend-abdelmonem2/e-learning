using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Quizzes.Queres.Quizzes.QuizCategory
{
    public sealed class ListQuizCategoriesQuery : IRequest<Domain.Entities.Quizzes.QuizCategory[]> { }
}
