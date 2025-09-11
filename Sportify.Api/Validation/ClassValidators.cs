using FluentValidation;
using Sportify.Api.DTOs.Class;

namespace Sportify.Api.Validation;

public sealed class ClassCreateDtoValidator : AbstractValidator<ClassCreateDto>
{
    public ClassCreateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CoachId).GreaterThan(0);
    }
}

public sealed class ClassUpdateDtoValidator : AbstractValidator<ClassUpdateDto>
{
    public ClassUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CoachId).GreaterThan(0);
    }
}
