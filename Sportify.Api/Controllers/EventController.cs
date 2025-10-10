using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Event;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class EventController : ControllerBase
{
    private readonly AppDbContext _db;

    public EventController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/Event?classId=&from=&to=&type=
    [HttpGet]
    public async Task<ActionResult<List<EventListDto>>> Search(
        [FromQuery] int? classId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? type,
        CancellationToken ct)
    {
        var q = _db.Events.AsNoTracking().Where(e => e.IsActive);

        if (classId.HasValue) q = q.Where(e => e.ClassId == classId.Value);
        if (from.HasValue) q = q.Where(e => e.StartAt >= from.Value);
        if (to.HasValue) q = q.Where(e => e.StartAt <= to.Value);
        if (type.HasValue) q = q.Where(e => (int)e.Type == type.Value);

        var list = await q
            .OrderBy(e => e.StartAt)
            .Select(e => new EventListDto
            {
                Id = e.Id,
                ClassId = e.ClassId,
                Type = e.Type,
                StartTime = e.StartAt,
                EndTime = e.EndAt,
                IsMandatory = e.IsMandatory,
                Title = e.Title
            })
            .ToListAsync(ct);

        return Ok(list);
    }

    // GET /api/Event/class/{classId}/schedule
    [HttpGet("class/{classId:int}/schedule")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<List<ClassScheduleItemDto>>> GetClassSchedule(
        int classId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        if (User.IsCoach())
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();

            var ownsClass = await _db.Classes
                .AsNoTracking()
                .AnyAsync(c => c.Id == classId && c.CoachId == me, ct);

            if (!ownsClass) return Forbid();
        }

        var start = from ?? DateTime.UtcNow.Date.AddDays(-7);
        var end = to ?? DateTime.UtcNow.Date.AddDays(30);

        var data = await _db.Events
            .AsNoTracking()
            .Where(e => e.ClassId == classId && e.IsActive)
            .Where(e => e.StartAt >= start && e.StartAt <= end)
            .OrderBy(e => e.StartAt)
            .Select(e => new
            {
                EventId = e.Id,
                StartAtUtc = e.StartAt,
                EndAtUtc = e.EndAt,
                Title = e.Title,
                IsMandatory = e.IsMandatory,
                Expected = e.Class != null ? e.Class.Students.Count(s => s.IsActive) : 0,
                Total = e.Attendances.Count(),
                Present = e.Attendances.Count(a => a.Status == AttendanceStatus.Present),
                Absent = e.Attendances.Count(a => a.Status == AttendanceStatus.Absent),
                Excused = e.Attendances.Count(a => a.Status == AttendanceStatus.Excused),
                Late = e.Attendances.Count(a => a.Status == AttendanceStatus.Late),
                UnknownMarked = e.Attendances.Count(a => a.Status == AttendanceStatus.Unknown)
            })
            .ToListAsync(ct);

        var list = data.Select(e => new ClassScheduleItemDto
        {
            EventId = e.EventId,
            StartAtUtc = e.StartAtUtc,
            EndAtUtc = e.EndAtUtc,
            Title = e.Title,
            IsMandatory = e.IsMandatory,
            ExpectedStudentCount = e.Expected,
            AttendanceTotal = e.Total,
            PresentCount = e.Present,
            AbsentCount = e.Absent,
            ExcusedCount = e.Excused,
            LateCount = e.Late,
            UnknownCount = e.UnknownMarked + Math.Max(0, e.Expected - e.Total)
        }).ToList();

        return Ok(list);
    }

    // GET /api/Event/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDetailDto>> GetById(int id, CancellationToken ct)
    {
        var e = await _db.Events
            .AsNoTracking()
            .Include(x => x.MatchDetail)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (e is null) return NotFound();

        var dto = new EventDetailDto
        {
            Id = e.Id,
            ClassId = e.ClassId,
            Type = e.Type,
            StartTime = e.StartAt,
            EndTime = e.EndAt,
            IsMandatory = e.IsMandatory,
            Title = e.Title,
            Description = e.Description,
            Notes = e.Notes,
            CreatedBy = e.CreatedBy,
            CreatedAt = e.CreatedAt,
            MatchDetail = e.MatchDetail is null ? null : new MatchDetailDto
            {
                OpponentName = e.MatchDetail.OpponentName,
                HomeScore = e.MatchDetail.HomeScore,
                AwayScore = e.MatchDetail.AwayScore,
                VenueAddress = e.MatchDetail.VenueAddress
            }
        };

        return Ok(dto);
    }

    // POST /api/Event
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<EventDetailDto>> Create([FromBody] EventCreateDto input, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var entity = new Event
        {
            ClassId = input.ClassId,
            Type = input.Type,
            StartAt = input.StartTime,
            EndAt = input.EndTime,
            IsMandatory = input.IsMandatory,
            Title = input.Title,
            Description = input.Description,
            Notes = input.Notes,
            CreatedBy = User.GetUserId() ?? Guid.Empty,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            MatchDetail = input.MatchDetail is null ? null : new EventMatchDetail
            {
                OpponentName = input.MatchDetail.OpponentName,
                HomeScore = input.MatchDetail.HomeScore,
                AwayScore = input.MatchDetail.AwayScore,
                VenueAddress = input.MatchDetail.VenueAddress
            }
        };

        _db.Events.Add(entity);
        await _db.SaveChangesAsync(ct);

        if (await SyncMandatoryAttendanceAsync(entity, previousClassId: null, ct))
        {
            await _db.SaveChangesAsync(ct);
        }

        var dto = new EventDetailDto
        {
            Id = entity.Id,
            ClassId = entity.ClassId,
            Type = entity.Type,
            StartTime = entity.StartAt,
            EndTime = entity.EndAt,
            IsMandatory = entity.IsMandatory,
            Title = entity.Title,
            Description = entity.Description,
            Notes = entity.Notes,
            CreatedBy = entity.CreatedBy,
            CreatedAt = entity.CreatedAt,
            MatchDetail = entity.MatchDetail is null ? null : new MatchDetailDto
            {
                OpponentName = entity.MatchDetail.OpponentName,
                HomeScore = entity.MatchDetail.HomeScore,
                AwayScore = entity.MatchDetail.AwayScore,
                VenueAddress = entity.MatchDetail.VenueAddress
            }
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT /api/Event/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Update(int id, [FromBody] EventUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var e = await _db.Events
            .Include(x => x.MatchDetail)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (e is null) return NotFound();

        var previousClassId = e.ClassId;
        e.ClassId = input.ClassId;
        e.Type = input.Type;
        e.StartAt = input.StartTime;
        e.EndAt = input.EndTime;
        e.IsMandatory = input.IsMandatory;
        e.Title = input.Title;
        e.Description = input.Description;
        e.Notes = input.Notes;

        if (input.MatchDetail is null)
        {
            if (e.MatchDetail != null) _db.EventMatchDetails.Remove(e.MatchDetail);
            e.MatchDetail = null;
        }
        else
        {
            if (e.MatchDetail == null)
            {
                e.MatchDetail = new EventMatchDetail
                {
                    OpponentName = input.MatchDetail.OpponentName,
                    HomeScore = input.MatchDetail.HomeScore,
                    AwayScore = input.MatchDetail.AwayScore,
                    VenueAddress = input.MatchDetail.VenueAddress
                };
            }
            else
            {
                e.MatchDetail.OpponentName = input.MatchDetail.OpponentName;
                e.MatchDetail.HomeScore = input.MatchDetail.HomeScore;
                e.MatchDetail.AwayScore = input.MatchDetail.AwayScore;
                e.MatchDetail.VenueAddress = input.MatchDetail.VenueAddress;
            }
        }

        await _db.SaveChangesAsync(ct);

        if (await SyncMandatoryAttendanceAsync(e, previousClassId, ct))
        {
            await _db.SaveChangesAsync(ct);
        }
        return NoContent();
    }

    private async Task<bool> SyncMandatoryAttendanceAsync(Event entity, int? previousClassId, CancellationToken ct)
    {
        var existing = await _db.Attendances
            .Where(a => a.EventId == entity.Id)
            .ToListAsync(ct);

        if (!entity.IsMandatory || !entity.ClassId.HasValue)
        {
            if (existing.Count > 0)
            {
                _db.Attendances.RemoveRange(existing);
                return true;
            }

            return false;
        }

        var changed = false;

        if (previousClassId.HasValue && previousClassId.Value != entity.ClassId.Value)
        {
            if (existing.Count > 0)
            {
                _db.Attendances.RemoveRange(existing);
                existing = new List<Attendance>();
                changed = true;
            }
        }

        foreach (var att in existing)
        {
            if (att.EventDateUtcSnapshot != entity.StartAt || att.ClassIdSnapshot != entity.ClassId)
            {
                att.EventDateUtcSnapshot = entity.StartAt;
                att.ClassIdSnapshot = entity.ClassId;
                changed = true;
            }
        }

        var studentIds = await _db.Classes
            .AsNoTracking()
            .Where(c => c.Id == entity.ClassId.Value && c.IsActive)
            .SelectMany(c => c.Students.Where(u => u.IsActive).Select(u => u.Id))
            .ToListAsync(ct);

        if (studentIds.Count == 0)
            return changed;

        var existingIds = existing.Select(a => a.StudentId).ToHashSet();

        foreach (var sid in studentIds)
        {
            if (!existingIds.Contains(sid))
            {
                _db.Attendances.Add(new Attendance
                {
                    EventId = entity.Id,
                    StudentId = sid,
                    Status = AttendanceStatus.Unknown,
                    Note = null,
                    RecordedBy = null,
                    RecordedAt = null,
                    EventDateUtcSnapshot = entity.StartAt,
                    ClassIdSnapshot = entity.ClassId
                });
                changed = true;
            }
        }

        return changed;
    }

    // DELETE /api/Event/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var e = await _db.Events.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return NotFound();

        _db.Events.Remove(e);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
