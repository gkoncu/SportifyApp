using System.Security.Claims;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Event;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class EventController : ControllerBase
{
    private readonly AppDbContext _db;

    public EventController(AppDbContext db) => _db = db;

    private bool IsInRole(string role) => User.IsInRole(role);
    private int? CurrentUserIdInt
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            return int.TryParse(raw, out var id) ? id : (int?)null;
        }
    }
    private Guid CurrentUserIdGuid
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return Guid.TryParse(raw, out var g) ? g : Guid.Empty;
        }
    }

    // POST /api/Event
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<int>> Create(EventCreateDto dto, CancellationToken ct)
    {
        if (IsInRole(RoleNames.Coach) && dto.ClassId.HasValue)
        {
            var classCoachId = await _db.Classes.Where(c => c.Id == dto.ClassId.Value)
                                                .Select(c => c.CoachId)
                                                .FirstOrDefaultAsync(ct);
            if (classCoachId.HasValue && classCoachId.Value != CurrentUserIdGuid)
                return Forbid();
        }

        var ev = new Event
        {
            ClassId = dto.ClassId,
            Type = dto.Type,
            StartAt = dto.StartTime,
            EndAt = dto.EndTime,
            IsMandatory = dto.IsMandatory,
            Title = dto.Title,
            Description = dto.Description,
            Notes = dto.Notes,
            CreatedBy = CurrentUserIdGuid,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _db.Events.Add(ev);
        await _db.SaveChangesAsync(ct);

        if (ev.IsMandatory && ev.ClassId.HasValue)
        {
            var studentIds = await _db.Classes
                .Where(c => c.Id == ev.ClassId.Value)
                .SelectMany(c => c.Students.Where(s => s.IsActive).Select(s => s.Id))
                .ToListAsync(ct);

            var existing = await _db.Attendances
                .Where(a => a.EventId == ev.Id)
                .Select(a => a.StudentId)
                .ToListAsync(ct);

            var missing = studentIds.Except(existing).ToList();

            foreach (var sid in missing)
            {
                _db.Attendances.Add(new Attendance
                {
                    EventId = ev.Id,
                    StudentId = sid,
                    Status = AttendanceStatus.Unknown,
                    EventDateUtcSnapshot = ev.StartAt,
                    ClassIdSnapshot = ev.ClassId
                });
            }

            if (missing.Any())
                await _db.SaveChangesAsync(ct);
        }

        return CreatedAtAction(nameof(Get), new { id = ev.Id }, ev.Id);
    }

    // GET /api/Event/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDetailDto>> Get(int id, CancellationToken ct)
    {
        var e = await _db.Events
            .Include(x => x.MatchDetail)
            .Where(x => x.IsActive)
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

    // GET /api/Event?from=XXXX-XX-XX&to=XXXX-XX-XX&classId=XX
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<List<EventListDto>>> List(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? classId,
        CancellationToken ct)
    {
        var q = _db.Events
            .AsNoTracking()
            .Include(e => e.Class)
            .Where(e => e.IsActive)
            .AsQueryable();

        if (User.IsInRole(RoleNames.Coach))
        {
            var me = CurrentUserIdGuid;
            q = q.Where(e => e.Class != null && e.Class.CoachId == me);
        }

        if (classId.HasValue)
        {
            if (classId.Value == 0)
                q = q.Where(e => e.ClassId == null);
            else
                q = q.Where(e => e.ClassId == classId.Value);
        }
        if (from.HasValue) q = q.Where(e => e.StartAt >= from.Value);
        if (to.HasValue) q = q.Where(e => e.StartAt < to.Value);

        var list = await q
            .Where(q => q.IsActive)
            .OrderBy(e => e.StartAt)
            .Select(e => new EventListDto
            {
                Id = e.Id,
                ClassId = e.ClassId,
                Type = e.Type,
                StartTime = e.StartAt,
                EndTime = e.EndAt,
                IsMandatory = e.IsMandatory,
                Title = e.Title,
                ClassName = e.Class != null ? e.Class.Name : null,
                Description = e.Description
            })
            .ToListAsync(ct);

        return Ok(list);
    }

    // POST /api/Event/generate
    [HttpPost("generate")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<BulkGenerateResultDto>> Generate(BulkGenerateDto dto, CancellationToken ct)
    {
        if (!dto.ClassId.HasValue) return BadRequest("ClassId is required");

        if (IsInRole(RoleNames.Coach))
        {
            var classCoachId = await _db.Classes.Where(c => c.Id == dto.ClassId.Value)
                                                .Select(c => c.CoachId)
                                                .FirstOrDefaultAsync(ct);
            if (classCoachId.HasValue && classCoachId.Value != CurrentUserIdGuid)
                return Forbid();
        }

        var created = 0;
        var skipped = new List<DateTime>();

        var duration = dto.DurationMinutes ?? 60;

        for (var day = dto.StartDate; day <= dto.EndDate; day = day.AddDays(1))
        {
            if (!dto.DaysOfWeek.Contains(day.DayOfWeek)) continue;

            var start = day.ToDateTime(dto.TimeOfDay, DateTimeKind.Utc);
            if (dto.SkipDates?.Contains(day) == true) { skipped.Add(start); continue; }

            var exists = await _db.Events.AnyAsync(e => e.ClassId == dto.ClassId && e.StartAt == start, ct);
            if (exists) { skipped.Add(start); continue; }

            var e = new Event
            {
                ClassId = dto.ClassId,
                Type = (EventType)dto.Type.GetValueOrDefault(),
                StartAt = start,
                EndAt = start.AddMinutes(duration),
                IsMandatory = dto.IsMandatory,
                Title = string.IsNullOrWhiteSpace(dto.TitlePattern) ? "Training" : dto.TitlePattern,
                CreatedBy = CurrentUserIdGuid,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _db.Events.Add(e);
            await _db.SaveChangesAsync(ct);
            created++;

            // Attendance seed: SADECE zorunlu etkinliklerde (ve sınıf bağlı)
            if (e.IsMandatory && e.ClassId.HasValue)
            {
                var studentIds = await _db.Classes
                    .Where(c => c.Id == e.ClassId.Value)
                    .SelectMany(c => c.Students.Where(s => s.IsActive).Select(s => s.Id))
                    .ToListAsync(ct);

                foreach (var sid in studentIds)
                {
                    _db.Attendances.Add(new Attendance
                    {
                        EventId = e.Id,
                        StudentId = sid,
                        Status = AttendanceStatus.Unknown,
                        EventDateUtcSnapshot = e.StartAt,
                        ClassIdSnapshot = e.ClassId
                    });
                }

                if (studentIds.Any())
                    await _db.SaveChangesAsync(ct);
            }
        }

        return Ok(new BulkGenerateResultDto { CreatedCount = created, Skipped = skipped });
    }

    // DELETE /api/Event/5
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ev = await _db.Events
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.Id == id, ct);
        if (ev is null) return NotFound();

        if (User.IsInRole(RoleNames.Coach) && ev.Class?.CoachId.HasValue == true && ev.Class!.CoachId!.Value != CurrentUserIdGuid)
            return Forbid();

        if (ev.IsActive)
        {
            ev.IsActive = false;
            await _db.SaveChangesAsync(ct);
        }

        return NoContent();
    }

    // PUT /api/Event/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Update(int id, EventUpdateDto dto, CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest();

        var ev = await _db.Events
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.Id == id, ct);
        if (ev is null) return NotFound();

        if (User.IsInRole(RoleNames.Coach) && ev.Class?.CoachId.HasValue == true && ev.Class!.CoachId!.Value != CurrentUserIdGuid)
            return Forbid();

        ev.ClassId = dto.ClassId;
        ev.Type = dto.Type;
        ev.StartAt = dto.StartTime;
        ev.EndAt = dto.EndTime;
        ev.IsMandatory = dto.IsMandatory;
        ev.Title = dto.Title;
        ev.Description = dto.Description;
        ev.Notes = dto.Notes;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

}
