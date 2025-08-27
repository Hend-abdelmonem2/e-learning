using Contract.Reviews.Response;
using FluentResults;
using Polly.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review.Repos
{
    public interface IReviewRepository
    {
        Task<Result> AddAsync(Domain.Entities.Reviews.Review review);

        Task<Result<Domain.Entities.Reviews.Review>> GetByIdAsync(Guid reviewId);
        Task<Result<Domain.Entities.Reviews.Review>> UpdateAsync(Domain.Entities.Reviews.Review review);

        Task<Result<IEnumerable<Domain.Entities.Reviews.Review>>> GetByCourseIdAsync(Guid courseId);

        Task<Result<double>> GetAverageRatingAsync(Guid courseId);
    }
}
