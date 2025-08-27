using Contract.Reviews.Response;
using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review.Queries.Models
{
    public sealed class GetReviewsByCourseIdQuery : IRequest<Result<IEnumerable<ReviewResponse>>>
    {
        public Guid CourseId { get; set; }

        public GetReviewsByCourseIdQuery(Guid courseId)
        {
            CourseId = courseId;
        }
    }
}
