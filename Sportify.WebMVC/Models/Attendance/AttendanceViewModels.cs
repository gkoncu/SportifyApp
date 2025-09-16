namespace Sportify.WebMVC.Models.Attendance;

public sealed class StudentMiniVm
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "";
    public int? ClassId { get; set; }
}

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
