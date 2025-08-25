using Contract.User.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.User.Validations
{
    public class ApplicationInstructorRequestValidator : AbstractValidator<ApplicationInstructorRequest>
    {
        public ApplicationInstructorRequestValidator()
        {
            
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MinimumLength(2).WithMessage("First name must be at least 2 characters.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MinimumLength(2).WithMessage("Last name must be at least 2 characters.")
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Phone number must be between 10 and 15 digits and may start with +.");

            RuleFor(x => x.NationalNumber)
                .NotEmpty().WithMessage("National number is required.")
                .Matches(@"^[0-9]{14}$").WithMessage("National number must be exactly 14 digits.");

            RuleFor(x => x.Experience)
                .MaximumLength(500).WithMessage("Experience must not exceed 500 characters.");
        }
    }
}
