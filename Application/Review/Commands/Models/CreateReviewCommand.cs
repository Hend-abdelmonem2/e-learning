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
    public sealed class CreateReviewCommand : IRequest<Result<ReviewResponse>>
    {
        public Guid CourseId { get; init; }
        public Guid UserId { get; init; }
        public int Rating { get; init; }
        public string? Comment { get; init; }

        public CreateReviewCommand(Guid courseId, Guid userId, int rating, string? comment)
        {
            CourseId = courseId;
            UserId = userId;
            Rating = rating;
            Comment = comment;
        }
    }
}
