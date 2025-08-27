using Application.Review.Queries.Models;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Review.Queries.Vaildators
{
    public sealed class GetReviewsByCourseIdQueryValidator : AbstractValidator<GetReviewsByCourseIdQuery>
    {
        public GetReviewsByCourseIdQueryValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("CourseId is required.");
        }
    }
}
