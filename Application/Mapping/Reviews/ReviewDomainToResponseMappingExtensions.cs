using Contract.Reviews.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping.Reviews
{
    public static class ReviewDomainToResponseMappingExtensions
    {
        public static ReviewResponse ToResponse(this  Domain.Entities.Reviews.Review review)
        {
            return new ReviewResponse(
                review.Id,
                review.Rating,
                review.Comment,
                review.CreatedAt,
                review.User.UserName
            );
        }
    }
}
