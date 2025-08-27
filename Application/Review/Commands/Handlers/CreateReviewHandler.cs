using Application.Mapping.Reviews;
using Application.Review.Commands.Models;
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

namespace Application.Review.Commands.Handlers
{
    public sealed class CreateReviewHandler : IRequestHandler<CreateReviewCommand, Result<ReviewResponse>>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly ILogger<CreateReviewHandler> _logger;

        public CreateReviewHandler(IReviewRepository reviewRepository, ILogger<CreateReviewHandler> logger)
        {
            _reviewRepository = reviewRepository;
            _logger = logger;
        }

        public async Task<Result<ReviewResponse>> Handle(CreateReviewCommand command, CancellationToken cancellationToken)
        {
            if (command == null)
            {
                _logger.LogError("Invalid command: command is null");
                return Result.Fail("Invalid command");
            }

            if (command.CourseId == Guid.Empty || command.UserId == Guid.Empty)
            {
                _logger.LogError("CourseId or UserId cannot be empty");
                return Result.Fail("CourseId or UserId cannot be empty");
            }

            if (command.Rating < 1 || command.Rating > 5)
            {
                _logger.LogError("Invalid rating {Rating}. Must be between 1 and 5", command.Rating);
                return Result.Fail("Rating must be between 1 and 5");
            }

            var review = new Domain.Entities.Reviews.Review
            {
                CourseId = command.CourseId,
                UserId = command.UserId,
                Rating = command.Rating,
                Comment = command.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _logger.LogInformation("Adding review for CourseId: {CourseId}, UserId: {UserId}", command.CourseId, command.UserId);

            var result = await _reviewRepository.AddAsync(review);
            if (result.IsFailed)
            {
                _logger.LogError("Failed to add review: {Errors}", result.Errors);
                return Result.Fail(result.Errors);
            }

            var response = review.ToResponse();

            _logger.LogInformation("Review {ReviewId} added successfully for CourseId {CourseId}", review.Id, command.CourseId);
            return Result.Ok(response);
        }

    }
}
