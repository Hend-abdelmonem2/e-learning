using Application.Review.Queries.Models;
using Application.Review.Repos;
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
    public class GetAverageRatingHandler : IRequestHandler<GetAverageRatingQuery, Result<double>>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly ILogger<GetAverageRatingHandler> _logger;

        public GetAverageRatingHandler(IReviewRepository reviewRepository, ILogger<GetAverageRatingHandler> logger)
        {
            _reviewRepository = reviewRepository;
            _logger = logger;
        }

        public async Task<Result<double>> Handle(GetAverageRatingQuery query, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Calculating average rating for Course {CourseId}", query.CourseId);

            var result = await _reviewRepository.GetAverageRatingAsync(query.CourseId);
            if (result.IsFailed)
            {
                _logger.LogWarning("No reviews found to calculate average rating for Course {CourseId}", query.CourseId);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("Average rating for Course {CourseId} is {Average}", query.CourseId, result.Value);

            return Result.Ok(result.Value);
        }
    }

}
