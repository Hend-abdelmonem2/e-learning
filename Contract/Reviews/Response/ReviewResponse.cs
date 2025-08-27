using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Reviews.Response
{
    public record ReviewResponse(
    Guid Id,
    int Rating,
    string? Comment,
    DateTime CreatedAt,
    string UserName
);
}
