using Contract.Questions.Responses;
using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question.Repos
{
    public interface IQuestionRepository
    {
        Task<Result<Domain.Entities.Reviews.Question>>AddAsync(Domain.Entities.Reviews.Question question);
        Task<Result<Domain.Entities.Reviews.Question>> GetByIdAsync(Guid id);
        Task<Result<IEnumerable<Domain.Entities.Reviews.Question>>> GetByCourseIdAsync(Guid courseId);
        Task<Result<IEnumerable<Domain.Entities.Reviews.Question>>> GetByUserIdAsync(Guid userId);
        Task<Result> UpdateAsync(Domain.Entities.Reviews.Question question);
        Task<Result> DeleteAsync(Guid id);
    }
}
