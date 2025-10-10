using System.Linq;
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

        if (entity.IsMandatory && entity.ClassId.HasValue)
        {
            await EnsureMandatoryAttendanceAsync(entity.Id, entity.ClassId.Value, entity.StartAt, ct);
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

        if (e.IsMandatory && e.ClassId.HasValue)
        {
            await EnsureMandatoryAttendanceAsync(e.Id, e.ClassId.Value, e.StartAt, ct);
        }

        return NoContent();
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

    private async Task EnsureMandatoryAttendanceAsync(int eventId, int classId, DateTime eventDate, CancellationToken ct)
    {
        var studentIds = await _db.Classes
            .AsNoTracking()
            .Where(c => c.Id == classId && c.IsActive)
            .SelectMany(c => c.Students.Where(u => u.IsActive).Select(u => u.Id))
            .ToListAsync(ct);

        if (studentIds.Count == 0)
            return;

        var existing = await _db.Attendances
            .AsNoTracking()
            .Where(a => a.EventId == eventId)
            .Select(a => a.StudentId)
            .ToListAsync(ct);

        var missing = studentIds.Except(existing).ToList();
        if (missing.Count == 0)
            return;

        foreach (var sid in missing)
        {
            _db.Attendances.Add(new Attendance
            {
                EventId = eventId,
                StudentId = sid,
                Status = AttendanceStatus.Unknown,
                RecordedBy = null,
                RecordedAt = null,
                EventDateUtcSnapshot = eventDate,
                ClassIdSnapshot = classId
            });
        }

        await _db.SaveChangesAsync(ct);
    }
}
