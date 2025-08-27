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
    public sealed class UpdateReviewCommandHandler : IRequestHandler<UpdateReviewCommand, Result<ReviewResponse>>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly ILogger<UpdateReviewCommandHandler> _logger;

        public UpdateReviewCommandHandler(IReviewRepository reviewRepository, ILogger<UpdateReviewCommandHandler> logger)
        {
            _reviewRepository = reviewRepository;
            _logger = logger;
        }

        public async Task<Result<ReviewResponse>> Handle(UpdateReviewCommand command, CancellationToken cancellationToken)
        {
            var existingReviewResult = await _reviewRepository.GetByIdAsync(command.ReviewId);

            if (existingReviewResult.IsFailed || existingReviewResult.Value == null)
            {
                _logger.LogWarning("Review with Id {ReviewId} not found", command.ReviewId);
                return Result.Fail("Review not found");
            }

            var review = existingReviewResult.Value;
            review.Rating = command.Rating;
            review.Comment = command.Comment;
            

            var updateResult = await _reviewRepository.UpdateAsync(review);

            if (updateResult.IsFailed)
            {
                _logger.LogError("Failed to update review {ReviewId}: {Errors}", command.ReviewId, updateResult.Errors);
                return Result.Fail(updateResult.Errors);
            }
            var response = review.ToResponse();

            _logger.LogInformation("Review {ReviewId} updated successfully", command.ReviewId);
            return Result.Ok(response);
        }
    }
}
