using System;
using System.Collections.Generic;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Models.Attendance;

public sealed class AttendanceScheduleVm
{
    public List<ClassViewModel> Classes { get; set; } = new();
    public int SelectedClassId { get; set; }
    public DateTime RangeStartUtc { get; set; }
    public DateTime RangeEndUtc { get; set; }
    public List<AttendanceScheduleItemVm> Events { get; set; } = new();
}

public sealed class AttendanceScheduleItemVm
{
    public int EventId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public bool IsMandatory { get; set; }
    public string? Title { get; set; }
    public AttendanceSummaryVm Summary { get; set; } = new();
}

public sealed class AttendanceSummaryVm
{
    public int Total { get; set; }
    public int Present { get; set; }
    public int Absent { get; set; }
    public int Excused { get; set; }
    public int Late { get; set; }
    public int Unknown { get; set; }
}

public sealed class EventAttendanceVm
{
    public int EventId { get; set; }
    public int? ClassId { get; set; }
    public string? Title { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public bool IsMandatory { get; set; }
    public List<EventAttendanceRowVm> Items { get; set; } = new();
}

public sealed class EventAttendanceRowVm
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }
}

public sealed class EventAttendancePostModel
{
    public int EventId { get; set; }
    public List<EventAttendancePostItem> Items { get; set; } = new();
}

public sealed class EventAttendancePostItem
{
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }
}
