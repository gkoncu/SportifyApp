using Sportify.Shared.Constants;
using System.ComponentModel.DataAnnotations;

namespace Sportify.Api.DTOs.Event;

public sealed class EventListDto
{
    public int Id { get; set; }
    public int? ClassId { get; set; }
    public EventType Type { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsMandatory { get; set; }
    public string? Title { get; set; }
    public string? ClassName { get; set; }
    public string? Description { get; set; }
}

public sealed class MatchDetailDto
{
    public string? OpponentName { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public string? VenueAddress { get; set; }
}

public sealed class EventDetailDto
{
    public int Id { get; set; }
    public int? ClassId { get; set; }
    public EventType Type { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsMandatory { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public MatchDetailDto? MatchDetail { get; set; }
}

public sealed class EventCreateDto
{
    public int? ClassId { get; set; }
    public EventType Type { get; set; } = EventType.Training;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsMandatory { get; set; } = false;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public MatchDetailDto? MatchDetail { get; set; }
}

public sealed class EventUpdateDto
{
    public int Id { get; set; }
    public int? ClassId { get; set; }
    public EventType Type { get; set; } = EventType.Training;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsMandatory { get; set; } = false;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public MatchDetailDto? MatchDetail { get; set; }
}

public sealed class BulkGenerateDto
{
    [Required]
    public int? ClassId { get; set; }

    [Required]
    public DateOnly StartDate { get; set; }

    [Required]
    public DateOnly EndDate { get; set; }

    [Required]
    public TimeOnly TimeOfDay { get; set; }

    [Required]
    public HashSet<DayOfWeek> DaysOfWeek { get; set; } = new();

    public int? DurationMinutes { get; set; } = 60;

    public bool IsMandatory { get; set; } = true;

    public string? TitlePattern { get; set; }

    public HashSet<DateOnly>? SkipDates { get; set; }

    public int? Type { get; set; }
}

public sealed class BulkGenerateResultDto
{
    public int CreatedCount { get; set; }
    public List<DateTime> Skipped { get; set; } = new();
}

public sealed class EventGenerateRequest
{
    public int? ClassId { get; set; }
    public DateTime StartDate { get; set; }
    public TimeSpan StartTimeOfDay { get; set; }
    public TimeSpan? EndTimeOfDay { get; set; }
    public int Weeks { get; set; }
    public byte Type { get; set; }
    public bool IsMandatory { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
}
