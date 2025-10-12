using Microsoft.AspNetCore.Mvc.Rendering;

namespace Sportify.WebMVC.Models.Attendance;

public sealed class AttendanceRowVm
{
    public int StudentId { get; set; }
    public string DisplayName { get; set; } = "";
    public bool Present { get; set; }
}

public sealed class AttendanceMarkPostModel
{
    public int ClassId { get; set; }
    public DateTime? DateUtc { get; set; }
    public List<int> PresentIds { get; set; } = new();
}

public sealed class EventAttendanceEditVm
{
    public int EventId { get; set; }
    public string? EventTitle { get; set; }
    public DateTime? StartTime { get; set; }
    public string? ClassName { get; set; }

    public List<EventAttendanceRowVm> Items { get; set; } = new();

    public IEnumerable<SelectListItem> StatusOptions => new[]
    {
        new SelectListItem("Unknown", "0"),
        new SelectListItem("Present", "1"),
        new SelectListItem("Absent", "2"),
        new SelectListItem("Excused", "3"),
        new SelectListItem("Late", "4"),
    };
}

public sealed class EventAttendanceRowVm
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public byte Status { get; set; } = 0;
    public string? Note { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
