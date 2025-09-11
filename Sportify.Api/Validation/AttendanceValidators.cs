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
