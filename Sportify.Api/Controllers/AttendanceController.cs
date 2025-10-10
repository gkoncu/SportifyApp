using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Attendance;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AttendanceController : ControllerBase
{
    private readonly AppDbContext _db;

    public AttendanceController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/Attendance/event/{eventId}
    [HttpGet("event/{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<EventAttendanceListDto>> GetByEvent(int eventId, CancellationToken ct)
    {
        var ev = await _db.Events
            .AsNoTracking()
            .Where(e => e.Id == eventId && e.IsActive)
            .Select(e => new
            {
                e.Id,
                e.ClassId,
                e.StartAt,
                e.EndAt,
                e.IsMandatory,
                e.Title,
                CoachId = e.Class!.CoachId
            })
            .FirstOrDefaultAsync(ct);

        if (ev is null) return NotFound();

        if (User.IsCoach())
        {
            var uid = User.GetUserId();
            if (uid == null || ev.CoachId == null || ev.CoachId.Value != uid.Value)
                return Forbid();
        }

        if (ev.ClassId is null)
            return Ok(new EventAttendanceListDto
            {
                EventId = ev.Id,
                ClassId = null,
                StartAt = ev.StartAt,
                EndAt = ev.EndAt,
                Title = ev.Title,
                IsMandatory = ev.IsMandatory,
                Items = new()
            });

        var students = await _db.Classes
            .AsNoTracking()
            .Where(c => c.Id == ev.ClassId.Value && c.IsActive)
            .SelectMany(c => c.Students.Where(u => u.IsActive))
            .Select(u => new
            {
                u.Id,
                Name = u.FullName
            })
            .ToListAsync(ct);

        var studentIds = students.Select(s => s.Id).ToList();

        var existing = await _db.Attendances
            .AsNoTracking()
            .Where(a => a.EventId == ev.Id && studentIds.Contains(a.StudentId))
            .Select(a => new { a.StudentId, a.Status, a.Note })
            .ToListAsync(ct);

        var map = existing.ToDictionary(a => a.StudentId, a => a);

        var dto = new EventAttendanceListDto
        {
            EventId = ev.Id,
            ClassId = ev.ClassId,
            StartAt = ev.StartAt,
            EndAt = ev.EndAt,
            Title = ev.Title,
            IsMandatory = ev.IsMandatory,
            Items = students
                .Select(s => new EventAttendanceItemDto
                {
                    StudentId = s.Id,
                    StudentName = s.Name,
                    Status = map.TryGetValue(s.Id, out var ex) ? ex.Status : AttendanceStatus.Unknown,
                    Note = map.TryGetValue(s.Id, out var ex2) ? ex2.Note : null
                })
                .OrderBy(x => x.StudentName)
                .ToList()
        };

        return Ok(dto);
    }

    // PUT /api/Attendance/event/{eventId}
    [HttpPut("event/{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> UpdateByEvent(int eventId, [FromBody] UpdateEventAttendanceRequest input, CancellationToken ct)
    {
        if (input?.Items == null || input.Items.Count == 0)
            return NoContent();

        var ev = await _db.Events
            .AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => new { e.Id, e.ClassId, e.StartAt, CoachId = e.Class!.CoachId })
            .FirstOrDefaultAsync(ct);

        if (ev is null) return NotFound();

        if (User.IsCoach())
        {
            var uid = User.GetUserId();
            if (uid == null || ev.CoachId == null || ev.CoachId.Value != uid.Value)
                return Forbid();
        }

        var now = DateTime.UtcNow;
        var userId = User.GetUserId();

        var studentIds = input.Items.Select(i => i.StudentId).Distinct().ToList();

        var existing = await _db.Attendances
            .Where(a => a.EventId == eventId && studentIds.Contains(a.StudentId))
            .ToDictionaryAsync(a => a.StudentId, ct);

        HashSet<int>? allowedStudents = null;
        if (ev.ClassId.HasValue)
        {
            var list = await _db.Users
                .AsNoTracking()
                .Where(u => u.ClassId == ev.ClassId.Value && u.IsActive)
                .Select(u => u.Id)
                .ToListAsync(ct);

            allowedStudents = list.ToHashSet();
        }

        foreach (var it in input.Items)
        {
            var sanitizedNote = string.IsNullOrWhiteSpace(it.Note) ? null : it.Note.Trim();

            if (existing.TryGetValue(it.StudentId, out var row))
            {
                row.Status = it.Status;
                row.Note = sanitizedNote;
                row.RecordedBy = userId;
                row.RecordedAt = now;
            }
            else
            {
                if (ev.ClassId.HasValue)
                {
                    if (allowedStudents is null || !allowedStudents.Contains(it.StudentId))
                        return BadRequest($"Öğrenci {it.StudentId} bu sınıfın aktif listesinde bulunmuyor.");
                }

                _db.Attendances.Add(new Domain.Entities.Attendance
                {
                    EventId = eventId,
                    StudentId = it.StudentId,
                    Status = it.Status,
                    Note = sanitizedNote,
                    RecordedBy = userId,
                    RecordedAt = now,
                    EventDateUtcSnapshot = ev.StartAt,
                    ClassIdSnapshot = ev.ClassId
                });
            }
        }

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // GET /api/Attendance/student/{studentId}?from=&to=&classId=
    [HttpGet("student/{studentId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<StudentAttendanceHistoryDto>> GetStudentHistory(int studentId, DateTime? from, DateTime? to, int? classId, CancellationToken ct)
    {
        var q = _db.Attendances.AsNoTracking().Where(a => a.StudentId == studentId);

        if (from.HasValue) q = q.Where(a => (a.EventDateUtcSnapshot ?? a.RecordedAt) >= from.Value);
        if (to.HasValue) q = q.Where(a => (a.EventDateUtcSnapshot ?? a.RecordedAt) <= to.Value);
        if (classId.HasValue) q = q.Where(a => (a.ClassIdSnapshot ?? a.Event!.ClassId) == classId.Value);

        var list = await q
            .Select(a => new StudentAttendanceHistoryItem
            {
                AttendanceId = a.Id,
                EventId = a.EventId,
                EventDateUtc = a.EventDateUtcSnapshot ?? (DateTime?)a.Event!.StartAt,
                ClassId = a.ClassIdSnapshot ?? a.Event!.ClassId,
                Type = a.Event != null ? (int?)a.Event.Type : null,
                Title = a.Event != null ? a.Event.Title : null,
                Status = a.Status,
                Note = a.Note
            })
            .OrderByDescending(x => x.EventDateUtc)
            .ToListAsync(ct);

        return Ok(new StudentAttendanceHistoryDto
        {
            StudentId = studentId,
            Items = list
        });
    }
    // GET /api/Attendance/class/{classId}/schedule
    [HttpGet("class/{classId:int}/schedule")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<ClassAttendanceScheduleDto>> GetSchedule(int classId, DateTime? from, DateTime? to, CancellationToken ct)
    {
        var cls = await _db.Classes
            .AsNoTracking()
            .Where(c => c.Id == classId && c.IsActive)
            .Select(c => new { c.Id, c.CoachId })
            .FirstOrDefaultAsync(ct);

        if (cls is null) return NotFound();

        if (User.IsCoach())
        {
            var uid = User.GetUserId();
            if (uid == null || cls.CoachId == null || cls.CoachId.Value != uid.Value)
                return Forbid();
        }

        var rangeStart = (from ?? DateTime.UtcNow.Date).Date;
        var rangeEnd = (to ?? rangeStart.AddDays(14)).Date;
        if (rangeEnd < rangeStart)
            return BadRequest("Tarih aralığı geçersiz.");

        var rangeEndExclusive = rangeEnd.AddDays(1);

        var studentCount = await _db.Users
            .AsNoTracking()
            .Where(u => u.ClassId == classId && u.IsActive)
            .CountAsync(ct);

        var events = await _db.Events
            .AsNoTracking()
            .Where(e => e.ClassId == classId && e.IsActive && e.StartAt >= rangeStart && e.StartAt < rangeEndExclusive)
            .Select(e => new
            {
                e.Id,
                e.StartAt,
                e.EndAt,
                e.IsMandatory,
                e.Title
            })
            .OrderBy(e => e.StartAt)
            .ToListAsync(ct);

        var dto = new ClassAttendanceScheduleDto
        {
            ClassId = classId,
            RangeStartUtc = rangeStart,
            RangeEndUtc = rangeEnd
        };

        if (events.Count == 0)
            return Ok(dto);

        var eventIds = events.Select(e => e.Id).ToList();

        var statusGroups = await _db.Attendances
            .AsNoTracking()
            .Where(a => a.EventId.HasValue && eventIds.Contains(a.EventId.Value))
            .GroupBy(a => new { a.EventId, a.Status })
            .Select(g => new
            {
                EventId = g.Key.EventId!.Value,
                Status = g.Key.Status,
                Count = g.Count()
            })
            .ToListAsync(ct);

        var statusLookup = statusGroups
            .GroupBy(x => x.EventId)
            .ToDictionary(g => g.Key, g => g.ToDictionary(x => x.Status, x => x.Count));

        foreach (var ev in events)
        {
            statusLookup.TryGetValue(ev.Id, out var statsForEvent);

            var summary = new AttendanceSummaryDto
            {
                Present = statsForEvent?.TryGetValue(AttendanceStatus.Present, out var present) == true ? present : 0,
                Absent = statsForEvent?.TryGetValue(AttendanceStatus.Absent, out var absent) == true ? absent : 0,
                Excused = statsForEvent?.TryGetValue(AttendanceStatus.Excused, out var excused) == true ? excused : 0,
                Late = statsForEvent?.TryGetValue(AttendanceStatus.Late, out var late) == true ? late : 0,
                Unknown = statsForEvent?.TryGetValue(AttendanceStatus.Unknown, out var unknown) == true ? unknown : 0
            };

            var recorded = summary.Present + summary.Absent + summary.Excused + summary.Late + summary.Unknown;

            if (ev.IsMandatory)
            {
                if (recorded < studentCount)
                {
                    summary.Unknown += studentCount - recorded;
                    recorded = studentCount;
                }

                summary.Total = studentCount;
            }
            else
            {
                summary.Total = recorded;
            }

            dto.Events.Add(new ClassAttendanceScheduleItemDto
            {
                EventId = ev.Id,
                StartAt = ev.StartAt,
                EndAt = ev.EndAt,
                IsMandatory = ev.IsMandatory,
                Title = ev.Title,
                Summary = summary
            });
        }

        return Ok(dto);
    }

}
