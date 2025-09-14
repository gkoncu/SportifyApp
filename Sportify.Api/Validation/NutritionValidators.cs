using FluentValidation;
using Sportify.Api.DTOs.Nutrition;

namespace Sportify.Api.Validation;

public sealed class NutritionPlanCreateDtoValidator : AbstractValidator<NutritionPlanCreateDto>
{
    public NutritionPlanCreateDtoValidator()
    {
        RuleFor(x => x.Team).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FilePath).NotEmpty();
        RuleFor(x => x.StartDate).LessThan(x => x.EndDate)
            .WithMessage("StartDate, EndDate'den önce olmalı.");
    }
}

public sealed class NutritionPlanUpdateDtoValidator : AbstractValidator<NutritionPlanUpdateDto>
{
    public NutritionPlanUpdateDtoValidator()
    {
        RuleFor(x => x.Team).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FilePath).NotEmpty();
        RuleFor(x => x.StartDate).LessThan(x => x.EndDate)
            .WithMessage("StartDate, EndDate'den önce olmalı.");
    }
}
