using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Reviews.Requests
{
    public record CreateReviewRequest(Guid CourseId, Guid UserId, int Rating, string? Comment);
}
