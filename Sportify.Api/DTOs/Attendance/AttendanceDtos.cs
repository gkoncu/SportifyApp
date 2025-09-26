using Sportify.Shared.Constants;

namespace Sportify.Api.DTOs.Attendance;

public sealed class AttendanceListDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ClassId { get; set; }
    public DateTime Date { get; set; }
    public bool Present { get; set; }
}

public sealed class AttendanceDetailDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ClassId { get; set; }
    public DateTime Date { get; set; }
    public bool Present { get; set; }
    public string? Note { get; set; }
}

public sealed class AttendanceCreateDto
{
    public int UserId { get; set; }
    public int ClassId { get; set; }
    public DateTime Date { get; set; }
    public bool Present { get; set; }
    public string? Note { get; set; }
}

public sealed class AttendanceUpdateDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ClassId { get; set; }
    public DateTime Date { get; set; }
    public bool Present { get; set; }
    public string? Note { get; set; }
}

public sealed class AttendanceMarkDto
{
    public int ClassId { get; set; }
    public DateTime? DateUtc { get; set; }
    public List<int> PresentIds { get; set; } = new();
}