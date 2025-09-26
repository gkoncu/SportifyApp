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

public sealed class CreateEventRequestValidator : AbstractValidator<CreateEventRequest>
{
    public CreateEventRequestValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.StartAt).NotEmpty();
        RuleFor(x => x.Title).MaximumLength(120);
        RuleFor(x => x.Description).MaximumLength(512);
        RuleFor(x => x.Notes).MaximumLength(512);

        RuleFor(x => x).Must(x => !x.EndAt.HasValue || x.EndAt > x.StartAt)
            .WithMessage("EndAt, StartAt'tan büyük olmalı.");

        When(x => x.Type == Shared.Constants.EventType.Match, () =>
        {
            RuleFor(x => x.MatchDetail!.OpponentName).MaximumLength(120);
            RuleFor(x => x.MatchDetail!.VenueAddress).MaximumLength(256);
        });
    }
}

public sealed class UpdateEventRequestValidator : AbstractValidator<UpdateEventRequest>
{
    public UpdateEventRequestValidator()
    {
        RuleFor(x => x.Title).MaximumLength(120);
        RuleFor(x => x.Description).MaximumLength(512);
        RuleFor(x => x.Notes).MaximumLength(512);
        RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue);

        RuleFor(x => x).Must(x =>
            !x.StartAt.HasValue || !x.EndAt.HasValue || x.EndAt > x.StartAt)
            .WithMessage("EndAt, StartAt'tan büyük olmalı.");

        When(x => x.Type.HasValue && x.Type.Value == Shared.Constants.EventType.Match && x.MatchDetail != null, () =>
        {
            RuleFor(x => x.MatchDetail!.OpponentName).MaximumLength(120);
            RuleFor(x => x.MatchDetail!.VenueAddress).MaximumLength(256);
        });
    }
}

public sealed class BulkGenerateRequestValidator : AbstractValidator<BulkGenerateRequest>
{
    public BulkGenerateRequestValidator()
    {
        RuleFor(x => x.ClassId).GreaterThan(0);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).NotEmpty().GreaterThanOrEqualTo(x => x.StartDate);
        RuleFor(x => x.DaysOfWeek).NotEmpty();
        RuleFor(x => x.TitlePattern).MaximumLength(120).When(x => !string.IsNullOrWhiteSpace(x.TitlePattern));
        RuleForEach(x => x.SkipDates!).NotEmpty().When(x => x.SkipDates != null);
    }
}
