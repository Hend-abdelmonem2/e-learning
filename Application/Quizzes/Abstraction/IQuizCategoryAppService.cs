using Contract.QuizCategories.Request;
using Contract.QuizCategories.Response;
using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Quizzes.Abstraction
{
    public interface IQuizCategoryAppService
    {
        Task<QuizCategoryResponse?> GetAsync(Guid id, CancellationToken cancellationToken = default);
        Task<QuizCategoryResponse[]> ListAsync(CancellationToken cancellationToken = default);
        Task<Result> CreateAsync(QuizCategoryRequest request, CancellationToken cancellationToken = default);
        Task<Result> UpdateAsync(Guid id, QuizCategoryRequest request, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
