using AutoMapper;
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
    private readonly IMapper _mapper;

    public AttendanceController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // GET /api/Attendance/event/{eventId}
    // Sınıf yoklama ekranı – aktif öğrencileri getir + varsa Attendance ile birleştir (DB yazmaz)
    [HttpGet("event/{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<EventAttendanceListDto>> GetByEvent(int eventId, CancellationToken ct)
    {
        var ev = await _db.Events
            .AsNoTracking()
            .Where(e => e.Id == eventId && e.IsActive)
            .Select(e => new { e.Id, e.ClassId, e.StartAt, CoachId = e.Class!.CoachId })
            .FirstOrDefaultAsync(ct);

        if (ev is null) return NotFound();

        // Coach data-scope
        if (User.IsCoach())
        {
            var uid = User.GetUserId();
            if (uid == null || ev.CoachId == null || ev.CoachId.Value != uid.Value)
                return Forbid();
        }

        if (ev.ClassId is null)
            return Ok(new EventAttendanceListDto { EventId = ev.Id, ClassId = null, Items = new() });

        // NOTE: User üzerinde "Classes" navigasyonu yok; Class üzerinden çekiyoruz
        var students = await _db.Classes
            .AsNoTracking()
            .Where(c => c.Id == ev.ClassId.Value && c.IsActive)
            .SelectMany(c => c.Students.Where(u => u.IsActive))
            .Select(u => new
            {
                u.Id,
                // FullName projende mevcut (rollback setinde tipik). Eğer farklıysa burayı o property ile değiştir.
                Name = u.StudentName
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

        foreach (var it in input.Items)
        {
            if (existing.TryGetValue(it.StudentId, out var row))
            {
                row.Status = it.Status;
                row.Note = it.Note;
                row.RecordedBy = userId;
                row.RecordedAt = now;
            }
            else
            {
                _db.Attendances.Add(new Domain.Entities.Attendance
                {
                    EventId = eventId,
                    StudentId = it.StudentId,
                    Status = it.Status,
                    Note = it.Note,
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
}
