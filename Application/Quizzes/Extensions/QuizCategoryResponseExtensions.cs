using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contract.QuizCategories.Response;
using Domain.Entities.Quizzes;


namespace Application.Quizzes.Extensions
{

    public static class QuizCategoryResponseExtensions
    {
        public static QuizCategoryResponse ToResponse(this QuizCategory category)
        {
            return new QuizCategoryResponse(
                category.Id,
                category.Name,
                category.Description,
                category.CreatedAt
            );
        }
    }

}
