using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Questions.Requests
{
    public record CreateQuestionRequest(Guid CourseId, Guid UserId, string QuestionText);
}
