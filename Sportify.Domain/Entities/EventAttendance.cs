using Sportify.Shared.Constants;

namespace Sportify.Domain.Entities;

public class EventAttendance
{
    public int EventId { get; set; }
    public Event Event { get; set; } = default!;

    public int StudentId { get; set; }
    public User Student { get; set; } = default!;

    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }

    public Guid? RecordedBy { get; set; }
    public DateTime? RecordedAt { get; set; }
}
