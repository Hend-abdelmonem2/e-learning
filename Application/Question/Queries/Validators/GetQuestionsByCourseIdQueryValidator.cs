using Application.Question.Queries.Models;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question.Queries.Validators
{
    public sealed class GetQuestionsByCourseIdQueryValidator : AbstractValidator<GetQuestionsByCourseIdQuery>
    {
        public GetQuestionsByCourseIdQueryValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("CourseId is required.");
        }
    }

}
