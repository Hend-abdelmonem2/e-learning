using Contract.Reviews.Response;
using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review.Commands.Models
{
    public sealed class UpdateReviewCommand : IRequest<Result<ReviewResponse>>
    {
        public Guid ReviewId { get; init; }
        public int Rating { get; init; }
        public string? Comment { get; init; }

        public UpdateReviewCommand(Guid reviewId, int rating, string? comment)
        {
            ReviewId = reviewId;
            Rating = rating;
            Comment = comment;
        }
    }
}
