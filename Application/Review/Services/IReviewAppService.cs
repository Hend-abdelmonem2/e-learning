using Application.Review.Commands.Models;
using Contract.Reviews.Requests;
using Contract.Reviews.Response;
using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review.Services
{
    public interface IReviewAppService
    {
        Task<Result<ReviewResponse>> CreateAsync(CreateReviewRequest request, CancellationToken cancellationToken);
        Task<Result<ReviewResponse>> UpdateAsync(UpdateReviewCommand command, CancellationToken cancellationToken);
        Task<Result<IEnumerable<ReviewResponse>>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken);
        Task<Result<double>> GetAverageRatingAsync(Guid courseId, CancellationToken cancellationToken);
    }
}
