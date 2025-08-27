using Contract.Questions.Responses;
using Domain.Entities.Reviews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping.Questions
{
    public static class QuestionDomainToResponseMappingExtensions
    {
        public static QuestionResponse ToResponse(this Domain.Entities.Reviews.Question question)
        {
            return new QuestionResponse(
                question.Id,
                question.QuestionText,
                question.InstructorResponse,
                question.Status,
                question.CreatedAt,
                question.User.UserName
            );
        }
    }
}
