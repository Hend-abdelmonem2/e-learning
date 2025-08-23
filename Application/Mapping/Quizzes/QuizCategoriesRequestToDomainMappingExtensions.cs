using Contract.QuizCategories.Request;
using Domain.Entities.Quizzes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping.Quizzes
{
    public static class QuizCategoriesRequestToDomainMappingExtensions
    { 
        public static QuizCategory ToDomain(this QuizCategoryRequest request)
        { return new QuizCategory 
        { Name = request.Name, 
            Description = request.Description
        }; 
        } 
    }

   
}
