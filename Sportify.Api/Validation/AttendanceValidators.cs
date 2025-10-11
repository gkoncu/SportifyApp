using FluentValidation;
using Sportify.Api.DTOs.Attendance;

namespace Sportify.Api.Validation;

public sealed class AttendanceCreateDtoValidator : AbstractValidator<AttendanceCreateDto>
{
    public AttendanceCreateDtoValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.ClassId).GreaterThan(0);
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(1000).When(x => x.Note != null);
    }
}

public sealed class AttendanceUpdateDtoValidator : AbstractValidator<AttendanceUpdateDto>
{
    public AttendanceUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.ClassId).GreaterThan(0);
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(1000).When(x => x.Note != null);
    }
}

public sealed class AttendanceMarkDtoValidator : AbstractValidator<AttendanceMarkDto>
{
    public AttendanceMarkDtoValidator()
    {
        RuleFor(x => x.ClassId).GreaterThan(0);
        RuleForEach(x => x.PresentIds).GreaterThan(0);
    }
}

public sealed class UpdateEventAttendanceRequestValidator : AbstractValidator<UpdateEventAttendanceRequest>
{
    public UpdateEventAttendanceRequestValidator()
    {
        RuleForEach(x => x.Items).ChildRules(child =>
        {
            child.RuleFor(i => i.StudentId).GreaterThan(0);
            child.RuleFor(i => i.Status).IsInEnum();
            child.RuleFor(i => i.Note).MaximumLength(256);
            child.RuleFor(i => i.RowVersion).NotNull().Must(rv => rv.Length > 0).WithMessage("RowVersion is required.");
        });
    }
}

public sealed class AttendancePatchRequestValidator : AbstractValidator<AttendancePatchRequest>
{
    public AttendancePatchRequestValidator()
    {
        RuleFor(x => x.AttendanceId).GreaterThan(0);
        RuleFor(x => x.RowVersion).NotNull().Must(rv => rv.Length > 0).WithMessage("RowVersion is required.");
        RuleFor(x => x.Note).MaximumLength(256).When(x => x.Note != null);
    }
}
