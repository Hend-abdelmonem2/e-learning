using Application.Question.Queries.Models;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question.Queries.Validators
{
    public sealed class GetQuestionsByUserIdQueryValidator : AbstractValidator<GetQuestionsByUserIdQuery>
    {
        public GetQuestionsByUserIdQueryValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");
        }
    }

}
