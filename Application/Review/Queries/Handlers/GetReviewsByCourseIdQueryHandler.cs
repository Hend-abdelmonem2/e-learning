using Application.Review.Queries.Models;
using Application.Review.Repos;
using Contract.Reviews.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review.Queries.Handlers
{
    public class GetReviewsByCourseIdHandler : IRequestHandler<GetReviewsByCourseIdQuery, Result<IEnumerable<ReviewResponse>>>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly ILogger<GetReviewsByCourseIdHandler> _logger;

        public GetReviewsByCourseIdHandler(IReviewRepository reviewRepository, ILogger<GetReviewsByCourseIdHandler> logger)
        {
            _reviewRepository = reviewRepository;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<ReviewResponse>>> Handle(GetReviewsByCourseIdQuery query, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching reviews for Course {CourseId}", query.CourseId);

            var result = await _reviewRepository.GetByCourseIdAsync(query.CourseId);
            if (result.IsFailed)
            {
                _logger.LogWarning("No reviews found for Course {CourseId}", query.CourseId);
                return Result.Fail(result.Errors);
            }

            var reviews = result.Value.Select(r => new ReviewResponse(
                r.Id,
                r.Rating,
                r.Comment,
                r.CreatedAt,
                r.User?.UserName ?? "Unknown"
            ));

            _logger.LogInformation("Fetched {Count} reviews for Course {CourseId}", reviews.Count(), query.CourseId);

            return Result.Ok(reviews);
        }
    }


}
