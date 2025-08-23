using Contract.QuizCategories.Response;
using Domain.Entities.Quizzes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping.Quizzes
{
    public static class QuizCategoriesDomainToResponseMappingExtensions
    { public static QuizCategoryResponse ToResponse(this QuizCategory category) 
        { return new QuizCategoryResponse
                (category.Id,
            category.Name,
            category.Description,
            category.CreatedAt); 
        }
    }
}
