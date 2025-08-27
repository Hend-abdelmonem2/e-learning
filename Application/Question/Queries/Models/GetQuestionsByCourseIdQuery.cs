using Contract.Questions.Responses;
using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question.Queries.Models
{
    public sealed record GetQuestionsByCourseIdQuery(Guid CourseId) : IRequest<Result<IEnumerable<QuestionResponse>>>;

}
