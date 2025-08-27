using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review.Queries.Models
{
    public sealed class GetAverageRatingQuery : IRequest<Result<double>>
    {
        public Guid CourseId { get; set; }

        public GetAverageRatingQuery(Guid courseId)
        {
            CourseId = courseId;
        }
    }

}
