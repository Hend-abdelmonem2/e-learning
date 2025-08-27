using Contract.Reviews.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping.Reviews
{
    public static class ReviewRequestToDomainMappingExtensions
    {
        public static Domain.Entities.Reviews.Review ToDomain(this CreateReviewRequest request)
        {
            return new Domain.Entities.Reviews.Review
            {
                CourseId = request.CourseId,
                UserId = request.UserId,
                Rating = request.Rating,
                Comment = request.Comment
            };
        }
    }
}
