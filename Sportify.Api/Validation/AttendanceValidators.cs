using FluentValidation;
using Sportify.Api.DTOs.Attendance;

namespace Sportify.Api.Validation;

public sealed class UpdateEventAttendanceRequestValidator : AbstractValidator<UpdateEventAttendanceRequest>
{
    public UpdateEventAttendanceRequestValidator()
    {
        RuleForEach(x => x.Items).ChildRules(child =>
        {
            child.RuleFor(i => i.StudentId).GreaterThan(0);
            child.RuleFor(i => i.Status).IsInEnum();
            child.RuleFor(i => i.Note).MaximumLength(256);
        });
    }
}
