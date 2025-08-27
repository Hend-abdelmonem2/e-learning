using Application.Question.Commands.Models;
using Contract.Questions.Requests;
using Contract.Questions.Responses;
using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question.Services
{
    public interface IQuestionAppService
    {
        Task<Result<QuestionResponse>> CreateAsync(CreateQuestionRequest request, CancellationToken cancellationToken);
        Task<Result<IEnumerable<QuestionResponse>>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken);
        Task<Result<IEnumerable<QuestionResponse>>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
        Task<Result<QuestionResponse>> UpdateAsync(UpdateQuestionCommand command, CancellationToken cancellationToken);
        Task<Result> DeleteAsync(Guid questionId, CancellationToken cancellationToken);
        Task<Result<QuestionResponse>> GetByIdAsync(Guid questionId, CancellationToken cancellationToken);
    }
}
