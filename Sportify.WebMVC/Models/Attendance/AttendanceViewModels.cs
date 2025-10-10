using Sportify.Shared.Constants;

namespace Sportify.WebMVC.Models.Attendance;

public sealed class AttendanceRowVm
{
    public int StudentId { get; set; }
    public string DisplayName { get; set; } = "";
    public bool Present { get; set; }
}

public sealed class AttendanceTodayVm
{
    public int ClassId { get; set; }
    public DateTime DateUtc { get; set; } = DateTime.UtcNow.Date;
    public List<AttendanceRowVm> Students { get; set; } = new();
}

public sealed class AttendanceMarkPostModel
{
    public int ClassId { get; set; }
    public DateTime? DateUtc { get; set; }
    public List<int> PresentIds { get; set; } = new();
}

public sealed class EventAttendanceRowVm
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Unknown;
    public string? Note { get; set; }
}

public sealed class EventAttendanceVm
{
    public int EventId { get; set; }
    public int? ClassId { get; set; }
    public DateTime EventDateUtc { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public List<EventAttendanceRowVm> Entries { get; set; } = new();
}
