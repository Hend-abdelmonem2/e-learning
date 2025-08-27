using Contract.Questions.Responses;
using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question.Commands.Models
{
    public sealed record CreateQuestionCommand(
     Guid CourseId,
     Guid UserId,
     string QuestionText
 ) : IRequest<Result<QuestionResponse>>;

}
