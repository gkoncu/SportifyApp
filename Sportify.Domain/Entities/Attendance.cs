using Sportify.Shared.Constants;

namespace Sportify.Domain.Entities;

public class Attendance
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public int? EventId { get; set; }
    public Event? Event { get; set; }

    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }

    public Guid? RecordedBy { get; set; }
    public DateTime? RecordedAt { get; set; }

    public DateTime? EventDateUtcSnapshot { get; set; }
    public int? ClassIdSnapshot { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
