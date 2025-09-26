using Sportify.Shared.Constants;

namespace Sportify.Api.DTOs.Event;

public sealed class EventListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int? ClassId { get; set; }
}

public sealed class EventDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int? ClassId { get; set; }
    public int? CoachId { get; set; }
}

public sealed class EventCreateDto
{
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int? ClassId { get; set; }
    public int? CoachId { get; set; }
}

public sealed class EventUpdateDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int? ClassId { get; set; }
    public int? CoachId { get; set; }
}

public sealed class EventListItemDto
{
    public int Id { get; set; }
    public int? ClassId { get; set; }
    public EventType Type { get; set; }
    public DateTime StartAt { get; set; } // UTC
    public DateTime? EndAt { get; set; }  // UTC
    public bool IsMandatory { get; set; }
    public string? Title { get; set; }
}

public sealed class MatchDetailDto
{
    public string? OpponentName { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public string? VenueAddress { get; set; }
}

public sealed class EventDetailDto : EventListItemDto
{
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public MatchDetailDto? MatchDetail { get; set; }
}

public sealed class CreateEventRequest
{
    public int? ClassId { get; set; } // null: kulüp/genel
    public EventType Type { get; set; }
    public DateTime StartAt { get; set; } // UTC
    public DateTime? EndAt { get; set; }  // UTC
    public bool IsMandatory { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public MatchDetailDto? MatchDetail { get; set; }
}

public sealed class UpdateEventRequest
{
    public EventType? Type { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public bool? IsMandatory { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public MatchDetailDto? MatchDetail { get; set; }
}

public sealed class BulkGenerateRequest
{
    public int ClassId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public List<DayOfWeek> DaysOfWeek { get; set; } = new();
    public TimeOnly TimeOfDay { get; set; }
    public int? DurationMinutes { get; set; }
    public bool IsMandatory { get; set; } = false;
    public string? TitlePattern { get; set; }
    public List<DateOnly>? SkipDates { get; set; }
}

public sealed class BulkGenerateResultDto
{
    public int CreatedCount { get; set; }
    public List<DateTime> Skipped { get; set; } = new(); // UTC StartAt listesi
}
