using Contract.Questions.Requests;
using Domain.Entities.Reviews;
using DomainShared.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping.Questions
{
    public static class QuestionRequestToDomainMappingExtensions
        {
            public static Domain.Entities.Reviews.Question ToDomain(this CreateQuestionRequest request)
            {
                return new Domain.Entities.Reviews.Question
                {
                    CourseId = request.CourseId,
                    UserId = request.UserId,
                    QuestionText = request.QuestionText,
                    Status = QuestionStatus.Pending 
                };
            }
        }

    }
