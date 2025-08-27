using Application.Review.Commands.Models;
using Application.Review.Queries.Models;
using Application.Review.Services;
using Contract.Reviews.Requests;
using Contract.Reviews.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review
{
    public class ReviewAppService: IReviewAppService
    {
        private readonly ILogger<ReviewAppService> _logger;
        private readonly ISender _sender;

        public ReviewAppService(ILogger<ReviewAppService> logger, ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }

        public async Task<Result<ReviewResponse>> CreateAsync(CreateReviewRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("ReviewAppService: CreateAsync called with request: {@Request}", request);

            var command = new CreateReviewCommand(request.CourseId, request.UserId, request.Rating, request.Comment);
            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogError("ReviewAppService: CreateAsync failed with errors: {@Errors}", result.Errors);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("ReviewAppService: Review created successfully for course {CourseId}", request.CourseId);
            return result; 
        }

        public async Task<Result<ReviewResponse>> UpdateAsync(UpdateReviewCommand command, CancellationToken cancellationToken)
        {
            _logger.LogInformation("ReviewAppService: UpdateAsync called with command: {@Command}", command);

            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogError("ReviewAppService: UpdateAsync failed with errors: {@Errors}", result.Errors);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("ReviewAppService: Review {ReviewId} updated successfully", command.ReviewId);
            return result;
        }

        public async Task<Result<IEnumerable<ReviewResponse>>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("ReviewAppService: GetByCourseIdAsync called for courseId: {CourseId}", courseId);

            var query = new GetReviewsByCourseIdQuery(courseId);
            var result = await _sender.Send(query, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning("ReviewAppService: No reviews found for course {CourseId}", courseId);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("ReviewAppService: Found {Count} reviews for course {CourseId}", result.Value.Count(), courseId);
            return result;
        }

        public async Task<Result<double>> GetAverageRatingAsync(Guid courseId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("ReviewAppService: GetAverageRatingAsync called for courseId: {CourseId}", courseId);

            var query = new GetAverageRatingQuery(courseId);
            var result = await _sender.Send(query, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning("ReviewAppService: No ratings found for course {CourseId}", courseId);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("ReviewAppService: Average rating for course {CourseId} is {Average}", courseId, result.Value);
            return result;
        }

        


    }
}
