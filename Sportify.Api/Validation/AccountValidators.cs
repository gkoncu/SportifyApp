using FluentValidation;
using Sportify.Api.DTOs.Account;

namespace Sportify.Api.Validation
{
    public class AccountValidators
    {
        public sealed class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
        {
            public UpdateStudentRequestValidator()
            {
                RuleFor(x => x.FirstName).MaximumLength(100).When(x => x.FirstName != null);
                RuleFor(x => x.LastName).MaximumLength(100).When(x => x.LastName != null);
                RuleFor(x => x.Team).MaximumLength(100).When(x => x.Team != null);
                RuleFor(x => x.Address).MaximumLength(256).When(x => x.Address != null);

                RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
                RuleFor(x => x.Phone).MinimumLength(7).MaximumLength(32).When(x => !string.IsNullOrWhiteSpace(x.Phone));

                RuleFor(x => x.FatherEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.FatherEmail));
                RuleFor(x => x.MotherEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.MotherEmail));

                RuleFor(x => x.StudentAge).InclusiveBetween(3, 100).When(x => x.StudentAge.HasValue);
            }
        }
    }
}
