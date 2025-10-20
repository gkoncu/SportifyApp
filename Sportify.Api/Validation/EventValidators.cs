using FluentValidation;
using Sportify.Api.DTOs.Event;
using Sportify.Shared.Constants;

namespace Sportify.Api.Validation;

public sealed class EventCreateDtoValidator : AbstractValidator<EventCreateDto>
{
    public EventCreateDtoValidator()
    {
        RuleFor(x => x.StartTime).NotEmpty();
        RuleFor(x => x.EndTime)
            .Must((m, end) => !end.HasValue || end > m.StartTime)
            .WithMessage("EndTime, StartTime'dan büyük olmalı.");

        RuleFor(x => x.Title).MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(512);
        RuleFor(x => x.Notes).MaximumLength(512);

        RuleFor(x => x.Type).IsInEnum();

        When(x => x.Type == EventType.Match && x.MatchDetail != null, () =>
        {
            RuleFor(x => x.MatchDetail!.OpponentName).MaximumLength(120);
            RuleFor(x => x.MatchDetail!.VenueAddress).MaximumLength(256);
        });
    }
}

public sealed class EventUpdateDtoValidator : AbstractValidator<EventUpdateDto>
{
    public EventUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.StartTime).NotEmpty();
        RuleFor(x => x.EndTime)
            .Must((m, end) => !end.HasValue || end > m.StartTime)
            .WithMessage("EndTime, StartTime'dan büyük olmalı.");

        RuleFor(x => x.Title).MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(512);
        RuleFor(x => x.Notes).MaximumLength(512);

        RuleFor(x => x.Type).IsInEnum();

        When(x => x.Type == EventType.Match && x.MatchDetail != null, () =>
        {
            RuleFor(x => x.MatchDetail!.OpponentName).MaximumLength(120);
            RuleFor(x => x.MatchDetail!.VenueAddress).MaximumLength(256);
        });
    }
}

public sealed class BulkGenerateRequestValidator : AbstractValidator<BulkGenerateDto>
{
    public BulkGenerateRequestValidator()
    {
        RuleFor(x => x.ClassId).GreaterThan(0);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).NotEmpty().GreaterThanOrEqualTo(x => x.StartDate);
        RuleFor(x => x.DaysOfWeek).NotEmpty();
        RuleFor(x => x.TitlePattern)
            .MaximumLength(120)
            .When(x => !string.IsNullOrWhiteSpace(x.TitlePattern));
        RuleForEach(x => x.SkipDates!)
            .NotEmpty()
            .When(x => x.SkipDates != null);
    }
}

public sealed class EventGenerateRequestValidator : AbstractValidator<EventGenerateRequest>
{
    public EventGenerateRequestValidator()
    {
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.StartTimeOfDay).NotEqual(default(TimeSpan)).WithMessage("Başlangıç saati zorunludur.");
        RuleFor(x => x.Weeks).GreaterThanOrEqualTo(1).LessThanOrEqualTo(52);
        RuleFor(x => x.Type).InclusiveBetween((byte)0, (byte)10);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Description).MaximumLength(1024);

        When(x => x.EndTimeOfDay.HasValue, () =>
        {
            RuleFor(x => x).Must(x => x.EndTimeOfDay!.Value > x.StartTimeOfDay)
                .WithMessage("Bitiş saati başlangıçtan büyük olmalıdır.");
        });
    }
}

public sealed class EventCreateUtcValidator : AbstractValidator<EventCreateDto>
{
    public EventCreateUtcValidator()
    {
        RuleFor(x => x.StartTime)
            .Must(IsUtc)
            .WithMessage("StartTime UTC (Z) olmalı.");

        When(x => x.EndTime.HasValue, () =>
        {
            RuleFor(x => x.EndTime!.Value)
                .Must(IsUtc)
                .WithMessage("EndTime UTC (Z) olmalı.");

            RuleFor(x => x)
                .Must(x => x.EndTime!.Value > x.StartTime)
                .WithMessage("EndTime, StartTime'dan büyük olmalı.");
        });
    }

    private static bool IsUtc(DateTime dt) => dt.Kind == DateTimeKind.Utc;
}

public sealed class EventUpdateUtcValidator : AbstractValidator<EventUpdateDto>
{
    public EventUpdateUtcValidator()
    {
        RuleFor(x => x.StartTime)
            .Must(IsUtc)
            .WithMessage("StartTime UTC (Z) olmalı.");

        When(x => x.EndTime.HasValue, () =>
        {
            RuleFor(x => x.EndTime!.Value)
                .Must(IsUtc)
                .WithMessage("EndTime UTC (Z) olmalı.");

            RuleFor(x => x)
                .Must(x => x.EndTime!.Value > x.StartTime)
                .WithMessage("EndTime, StartTime'dan büyük olmalı.");
        });
    }

    private static bool IsUtc(DateTime dt) => dt.Kind == DateTimeKind.Utc;
}
