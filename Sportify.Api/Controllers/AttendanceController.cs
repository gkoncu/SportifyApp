using System.Security.Claims;
using System.Linq;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Attendance;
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

    public AttendanceController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private bool IsInRole(string role) => User.IsInRole(role);

    private Guid CurrentUserIdGuid
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return Guid.TryParse(raw, out var g) ? g : Guid.Empty;
        }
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

        if (IsInRole(RoleNames.Coach) && ev.ClassId.HasValue && ev.Class?.CoachId != CurrentUserIdGuid)
            return Forbid();

        var students = await _db.Classes
            .Where(c => c.Id == ev.ClassId)
            .SelectMany(c => c.Students.Where(s => s.IsActive))
            .Select(s => new { s.Id, Name = (s.FirstName + " " + s.LastName).Trim() })
            .ToListAsync(ct);

        var attMap = await _db.Attendances
            .Where(a => a.EventId == eventId)
            .ToDictionaryAsync(a => a.StudentId, ct);

        var dto = new EventAttendanceListDto
        {
            EventId = eventId,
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

    // PUT /api/Attendance/event/{eventId}
    [HttpPut("event/{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> UpdateByEvent(int eventId, UpdateEventAttendanceRequest input, CancellationToken ct)
    {
        var ev = await _db.Events.Include(e => e.Class).FirstOrDefaultAsync(e => e.Id == eventId, ct);
        if (ev is null) return NotFound();

        if (IsInRole(RoleNames.Coach) && ev.ClassId.HasValue && ev.Class?.CoachId != CurrentUserIdGuid)
            return Forbid();

        foreach (var item in input.Items)
        {
            var entity = await _db.Attendances.FirstOrDefaultAsync(a => a.EventId == eventId && a.StudentId == item.StudentId, ct);
            var isNew = entity is null;

            if (isNew)
            {
                entity = new AttendanceEntity
                {
                    EventId = eventId,
                    StudentId = item.StudentId
                };
                _db.Attendances.Add(entity);
            }
            else
            {
                _db.Entry(entity!).Property(nameof(AttendanceEntity.RowVersion)).OriginalValue = item.RowVersion;
            }

            entity!.Status = item.Status;
            entity.Note = item.Note;
            entity.RecordedBy = CurrentUserIdGuid == Guid.Empty ? null : CurrentUserIdGuid;
            entity.RecordedAt = DateTime.UtcNow;
            entity.EventDateUtcSnapshot = ev.StartAt;
            entity.ClassIdSnapshot = ev.ClassId;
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
    public async Task<IActionResult> Patch(int attendanceId, AttendancePatchRequest input, CancellationToken ct)
    {
        if (attendanceId != input.AttendanceId) return BadRequest();

        var entity = await _db.Attendances
            .Include(a => a.Event)
            .ThenInclude(e => e.Class)
            .FirstOrDefaultAsync(a => a.Id == attendanceId, ct);

        if (entity is null) return NotFound();

        if (IsInRole(RoleNames.Coach) && entity.Event?.Class?.CoachId != CurrentUserIdGuid)
            return Forbid();

        var now = DateTime.UtcNow;
        var ended = entity.Event?.EndAt.HasValue == true ? entity.Event!.EndAt!.Value < now : entity.Event!.StartAt < now;
        if (ended && input.Status.HasValue && input.Note is null)
            return BadRequest(new { Message = "Closed event attendance change requires a Note." });

        _db.Entry(entity).Property(nameof(AttendanceEntity.RowVersion)).OriginalValue = input.RowVersion;

        if (input.Status.HasValue) entity.Status = input.Status.Value;
        if (input.Note != null) entity.Note = input.Note;

        entity.RecordedBy = CurrentUserIdGuid == Guid.Empty ? null : CurrentUserIdGuid;
        entity.RecordedAt = now;
        entity.EventDateUtcSnapshot = entity.Event?.StartAt ?? entity.EventDateUtcSnapshot;
        entity.ClassIdSnapshot = entity.Event?.ClassId ?? entity.ClassIdSnapshot;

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
}
