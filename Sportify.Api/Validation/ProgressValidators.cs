using FluentValidation;
using Sportify.Api.DTOs.Progress;

namespace Sportify.Api.Validation;

public sealed class ProgressCreateDtoValidator : AbstractValidator<ProgressCreateDto>
{
    public ProgressCreateDtoValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Notes).MaximumLength(4000).When(x => x.Notes != null);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}

public sealed class ProgressUpdateDtoValidator : AbstractValidator<ProgressUpdateDto>
{
    public ProgressUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Notes).MaximumLength(4000).When(x => x.Notes != null);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}
