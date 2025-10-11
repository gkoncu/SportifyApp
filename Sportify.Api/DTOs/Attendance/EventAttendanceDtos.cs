using Sportify.Shared.Constants;

namespace Sportify.Api.DTOs.Attendance;

public class EventAttendanceListDto
{
    public int EventId { get; set; }
    public int? ClassId { get; set; }
    public List<EventAttendanceItemDto> Items { get; set; } = new();
}

public class EventAttendanceItemDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Unknown;
    public string? Note { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}

public class UpdateEventAttendanceRequest
{
    public List<UpdateEventAttendanceItem> Items { get; set; } = new();
}

public class UpdateEventAttendanceItem
{
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Unknown;
    public string? Note { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}

public class StudentAttendanceHistoryResponse
{
    public int StudentId { get; set; }
    public List<StudentAttendanceHistoryItem> Items { get; set; } = new();
}

public class StudentAttendanceHistoryItem
{
    public int AttendanceId { get; set; }
    public int? EventId { get; set; }
    public DateTime? EventDateUtc { get; set; }
    public int? ClassId { get; set; }
    public int? Type { get; set; }
    public string? Title { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }
}

public class AttendancePatchRequest
{
    public int AttendanceId { get; set; }
    public AttendanceStatus? Status { get; set; }
    public string? Note { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
