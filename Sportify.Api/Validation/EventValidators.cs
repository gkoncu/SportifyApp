using FluentValidation;
using Sportify.Api.DTOs.Event;

namespace Sportify.Api.Validation;

public sealed class EventCreateDtoValidator : AbstractValidator<EventCreateDto>
{
    public EventCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.StartTime).LessThan(x => x.EndTime);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
        RuleFor(x => x.CoachId).GreaterThan(0).When(x => x.CoachId.HasValue);
    }
}

public sealed class EventUpdateDtoValidator : AbstractValidator<EventUpdateDto>
{
    public EventUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.StartTime).LessThan(x => x.EndTime);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
        RuleFor(x => x.CoachId).GreaterThan(0).When(x => x.CoachId.HasValue);
    }
}
