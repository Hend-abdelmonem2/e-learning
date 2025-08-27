using DomainShared.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Questions.Responses
{
    public record QuestionResponse(
     Guid Id,
     string QuestionText,
     string? InstructorResponse,
     QuestionStatus Status,
     DateTime CreatedAt,
     string UserName
 );
}
