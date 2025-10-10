using System;
using System.Collections.Generic;
using Sportify.Shared.Constants;

namespace Sportify.Api.DTOs.Attendance;

public class EventAttendanceListDto
{
    public int EventId { get; set; }
    public int? ClassId { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public string? Title { get; set; }
    public bool IsMandatory { get; set; }
    public List<EventAttendanceItemDto> Items { get; set; } = new();
}

public class EventAttendanceItemDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Unknown;
    public string? Note { get; set; }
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
}

public class StudentAttendanceHistoryDto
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

public class ClassAttendanceScheduleDto
{
    public int ClassId { get; set; }
    public DateTime RangeStartUtc { get; set; }
    public DateTime RangeEndUtc { get; set; }
    public List<ClassAttendanceScheduleItemDto> Events { get; set; } = new();
}

public class ClassAttendanceScheduleItemDto
{
    public int EventId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public bool IsMandatory { get; set; }
    public string? Title { get; set; }
    public AttendanceSummaryDto Summary { get; set; } = new();
}

public class AttendanceSummaryDto
{
    public int Total { get; set; }
    public int Present { get; set; }
    public int Absent { get; set; }
    public int Excused { get; set; }
    public int Late { get; set; }
    public int Unknown { get; set; }
}
