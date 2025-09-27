using Sportify.Shared.Constants;

namespace Sportify.Api.DTOs.Attendance;

public sealed class EventAttendanceListDto
{
    public int EventId { get; set; }
    public int? ClassId { get; set; }
    public List<EventAttendanceItemDto> Items { get; set; } = new();
}

public sealed class EventAttendanceItemDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }
}

public sealed class UpdateEventAttendanceRequest
{
    public List<UpdateEventAttendanceItem> Items { get; set; } = new();
}

public sealed class UpdateEventAttendanceItem
{
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }
}
