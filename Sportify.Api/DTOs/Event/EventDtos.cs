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
