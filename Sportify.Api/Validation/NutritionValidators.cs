using FluentValidation;
using Sportify.Api.DTOs.Nutrition;

namespace Sportify.Api.Validation;

public sealed class NutritionPlanCreateDtoValidator : AbstractValidator<NutritionPlanCreateDto>
{
    public NutritionPlanCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PlanText).NotEmpty().MaximumLength(8000);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}

public sealed class NutritionPlanUpdateDtoValidator : AbstractValidator<NutritionPlanUpdateDto>
{
    public NutritionPlanUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PlanText).NotEmpty().MaximumLength(8000);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}
