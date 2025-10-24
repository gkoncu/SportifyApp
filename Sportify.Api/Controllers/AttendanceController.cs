using System.Linq;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Attendance;
using Sportify.Api.Security;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using AttendanceEntity = Sportify.Domain.Entities.Attendance;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AttendanceController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IUserContext _userCtx;

    public AttendanceController(AppDbContext db, IMapper mapper, IUserContext userCtx)
    {
        _db = db;
        _mapper = mapper;
        _userCtx = userCtx;
    }

    // GET /api/Attendance/event/{eventId}
    [HttpGet("event/{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<EventAttendanceListDto>> GetByEvent(int eventId, CancellationToken ct)
    {
        var ev = await _db.Events
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.Id == eventId, ct);
        if (ev is null) return NotFound();

        if (_userCtx.IsCoach(User) && ev.ClassId.HasValue)
        {
            var coachId = _userCtx.GetUserIdAsGuid(User);
            if (!coachId.HasValue || ev.Class?.CoachId != coachId.Value)
                return Forbid();
        }

        var students = await _db.Classes
            .Where(c => c.Id == ev.ClassId)
            .SelectMany(c => c.Students.Where(s => s.IsActive))
            .Select(s => new { s.Id, Name = (s.FirstName + " " + s.LastName).Trim() })
            .ToListAsync(ct);

        var existing = await _db.Attendances
            .Where(a => a.EventId == eventId)
            .ToListAsync(ct);

        var attMap = existing.ToDictionary(a => a.StudentId);

        var now = DateTime.UtcNow;
        var recorder = _userCtx.GetUserIdAsGuid(User);
        var missingIds = students.Select(s => s.Id)
                                 .Where(id => !attMap.ContainsKey(id))
                                 .ToList();

        if (ev.IsMandatory && missingIds.Count > 0)
        {
            var newEntities = missingIds.Select(sid => new AttendanceEntity
            {
                StudentId = sid,
                EventId = eventId,
                Status = AttendanceStatus.Unknown,
                Note = null,
                RecordedBy = recorder,
                RecordedAt = now,
                EventDateUtcSnapshot = ev.StartAt,
                ClassIdSnapshot = ev.ClassId
            }).ToList();

            _db.Attendances.AddRange(newEntities);
            await _db.SaveChangesAsync(ct);

            foreach (var e2 in newEntities)
                attMap[e2.StudentId] = e2;

            Serilog.Log.Information("Attendance seed: added {Count} records for Event {EventId}", newEntities.Count, eventId);
        }

        var dto = new EventAttendanceListDto
        {
            EventId = ev.Id,
            ClassId = ev.ClassId,
            Items = students
                .Select(s => new EventAttendanceItemDto
                {
                    StudentId = s.Id,
                    StudentName = s.Name,
                    Status = attMap.TryGetValue(s.Id, out var ex) ? ex.Status : AttendanceStatus.Unknown,
                    Note = attMap.TryGetValue(s.Id, out var ex2) ? ex2.Note : null,
                    RowVersion = attMap.TryGetValue(s.Id, out var ex3) ? ex3.RowVersion : Array.Empty<byte>()
                })
                .OrderBy(x => x.StudentName)
                .ToList()
        };

        return Ok(dto);
    }

    // GET /api/Attendance/student/{studentId}?from=&to=
    [HttpGet("student/{studentId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<List<StudentAttendanceDto>>> GetByStudent(
        int studentId, DateTime? from, DateTime? to, CancellationToken ct)
    {
        if (_userCtx.IsCoach(User))
        {
            var can = await _userCtx.CanAccessStudentAsync(User, studentId, ct);
            if (!can) return Forbid();
        }

        var q = _db.Attendances
            .AsNoTracking()
            .Where(a => a.StudentId == studentId)
            .Include(a => a.Event)!.ThenInclude(e => e.Class)
            .AsQueryable();

        if (from.HasValue) q = q.Where(a => a.Event!.StartAt >= from.Value);
        if (to.HasValue) q = q.Where(a => a.Event!.StartAt < to.Value);

        var list = await q
            .OrderByDescending(a => a.Event!.StartAt)
            .Select(a => new StudentAttendanceDto
            {
                EventId = a.EventId,
                EventDate = a.Event!.StartAt,
                Title = a.Event!.Title,
                ClassName = a.Event!.Class != null ? a.Event.Class.Name : "Genel",
                Status = a.Status,
                Note = a.Note
            })
            .ToListAsync(ct);

        return Ok(list);
    }

    // PUT /api/Attendance/event/{eventId}
    [HttpPut("event/{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> UpdateByEvent(int eventId, UpdateEventAttendanceRequest input, CancellationToken ct)
    {
        if (input is null || input.Items is null || input.Items.Count == 0)
            return BadRequest(new { Message = "No items to update." });

        var ev = await _db.Events
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.Id == eventId, ct);
        if (ev is null) return NotFound();

        if (_userCtx.IsCoach(User) && ev.ClassId.HasValue)
        {
            var coachId = _userCtx.GetUserIdAsGuid(User);
            if (!coachId.HasValue || ev.Class?.CoachId != coachId.Value)
                return Forbid();
        }

        var now = DateTime.UtcNow;
        var actor = _userCtx.GetUserIdAsGuid(User);

        var existing = await _db.Attendances
            .Where(a => a.EventId == eventId)
            .ToListAsync(ct);
        var map = existing.ToDictionary(a => a.StudentId);

        foreach (var item in input.Items)
        {
            if (item.StudentId <= 0) continue;

            if (!map.TryGetValue(item.StudentId, out var entity))
            {
                entity = new AttendanceEntity
                {
                    StudentId = item.StudentId,
                    EventId = eventId,
                    Status = AttendanceStatus.Unknown,
                    EventDateUtcSnapshot = ev.StartAt,
                    ClassIdSnapshot = ev.ClassId
                };
                _db.Attendances.Add(entity);
                map[item.StudentId] = entity;
            }

            if (item.RowVersion is null || item.RowVersion.Length == 0)
                return BadRequest(new { Message = "RowVersion is required." });
            _db.Entry(entity).Property(x => x.RowVersion).OriginalValue = item.RowVersion;

            var oldStatus = entity.Status;
            var newStatus = item.Status;

            entity.Status = newStatus;
            entity.Note = string.IsNullOrWhiteSpace(item.Note) ? null : item.Note.Trim();
            entity.RecordedBy = actor;
            entity.RecordedAt = now;

            Serilog.Log.Information("Attendance change E:{EventId} S:{StudentId} {Old}->{New} by {User} at {AtUtc}",
                eventId, entity.StudentId, oldStatus, newStatus, actor, now);
        }

        try
        {
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { Message = "Concurrency conflict. Please refresh and retry." });
        }
    }

    // PATCH /api/Attendance/{attendanceId}
    [HttpPatch("{attendanceId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Patch(int attendanceId, AttendancePatchRequest dto, CancellationToken ct)
    {
        if (attendanceId <= 0) return BadRequest();

        var entity = await _db.Attendances
            .Include(a => a.Event)
            .ThenInclude(e => e.Class)
            .FirstOrDefaultAsync(a => a.Id == attendanceId, ct);
        if (entity is null) return NotFound();

        var ev = entity.Event!;

        if (_userCtx.IsCoach(User) && ev.ClassId.HasValue)
        {
            var coachId = _userCtx.GetUserIdAsGuid(User);
            if (!coachId.HasValue || ev.Class?.CoachId != coachId.Value)
                return Forbid();
        }

        if (dto.RowVersion is null || dto.RowVersion.Length == 0)
            return BadRequest(new { Message = "RowVersion is required." });

        _db.Entry(entity).Property(x => x.RowVersion).OriginalValue = dto.RowVersion;

        var now = DateTime.UtcNow;
        var actor = _userCtx.GetUserIdAsGuid(User);
        var oldStatus = entity.Status;

        if (dto.Status.HasValue)
            entity.Status = dto.Status.Value;

        if (dto.Note != null)
            entity.Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim();

        entity.RecordedBy = actor;
        entity.RecordedAt = now;
        entity.EventDateUtcSnapshot = ev.StartAt;
        entity.ClassIdSnapshot = ev.ClassId;

        try
        {
            await _db.SaveChangesAsync(ct);

            Serilog.Log.Information("Attendance patch E:{EventId} A:{AttendanceId} {Old}->{New} by {User} at {AtUtc}",
                ev.Id, entity.Id, oldStatus, entity.Status, actor, now);

            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { Message = "Concurrency conflict. Please refresh and retry." });
        }
    }
}
