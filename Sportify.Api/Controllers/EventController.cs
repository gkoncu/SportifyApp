using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Event;
using Sportify.Application.Services.Attendance;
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
    private readonly IAttendanceSyncService _attendanceSyncService;

    public EventController(AppDbContext db, IAttendanceSyncService attendanceSyncService)
    {
        _db = db;
        _attendanceSyncService = attendanceSyncService;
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
                ClassName = e.Class != null ? e.Class.Name : null,
                Type = e.Type,
                StartTime = e.StartAt,
                EndTime = e.EndAt,
                IsMandatory = e.IsMandatory,
                Title = e.Title,
                Description = e.Description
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
            .Include(x => x.Class)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (e is null) return NotFound();

        var dto = new EventDetailDto
        {
            Id = e.Id,
            ClassId = e.ClassId,
            ClassName = e.Class?.Name,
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

        (int Id, Guid? CoachId, string Name)? classInfo = null;
        if (input.ClassId.HasValue)
        {
            classInfo = await GetActiveClassInfoAsync(input.ClassId.Value, ct);
            if (classInfo is null) return NotFound("Sınıf bulunamadı.");

            if (User.IsCoach())
            {
                var me = User.GetUserId();
                if (me is null || classInfo.Value.CoachId != me)
                    return Forbid();
            }
        }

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
            await _attendanceSyncService.EnsureMandatoryAttendanceAsync(entity.Id, entity.ClassId.Value, entity.StartAt, ct);
        }

        var dto = new EventDetailDto
        {
            Id = entity.Id,
            ClassId = entity.ClassId,
            ClassName = classInfo?.Name,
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
            .Include(x => x.Class)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (e is null) return NotFound();

        (int Id, Guid? CoachId, string Name)? classInfo = null;
        if (input.ClassId.HasValue)
        {
            classInfo = await GetActiveClassInfoAsync(input.ClassId.Value, ct);
            if (classInfo is null) return NotFound("Sınıf bulunamadı.");
        }

        if (User.IsCoach())
        {
            var me = User.GetUserId();
            if (me is null)
                return Forbid();

            var currentCoach = e.Class?.CoachId;
            if (currentCoach.HasValue && currentCoach.Value != me)
                return Forbid();

            if (classInfo.HasValue && classInfo.Value.CoachId != me)
                return Forbid();
        }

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
            await _attendanceSyncService.EnsureMandatoryAttendanceAsync(e.Id, e.ClassId.Value, e.StartAt, ct);
        }

        return NoContent();
    }

    // DELETE /api/Event/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var e = await _db.Events
            .Include(x => x.Attendances)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return NotFound();

        if (e.Attendances is { Count: > 0 })
        {
            _db.Attendances.RemoveRange(e.Attendances);
        }

        _db.Events.Remove(e);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/Event/bulk-generate
    [HttpPost("bulk-generate")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<BulkGenerateResultDto>> BulkGenerate([FromBody] BulkGenerateRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var classInfo = await GetActiveClassInfoAsync(request.ClassId, ct);
        if (classInfo is null)
            return NotFound("Sınıf bulunamadı.");

        if (User.IsCoach())
        {
            var me = User.GetUserId();
            if (me is null || classInfo.Value.CoachId != me)
                return Forbid();
        }

        var skipDates = request.SkipDates is null
            ? new HashSet<DateOnly>()
            : request.SkipDates.Where(d => d >= request.StartDate && d <= request.EndDate).ToHashSet();

        var daySet = request.DaysOfWeek.Distinct().ToHashSet();

        var candidates = new List<(DateOnly Date, DateTime Start)>();
        for (var date = request.StartDate; date <= request.EndDate; date = date.AddDays(1))
        {
            if (!daySet.Contains(date.DayOfWeek))
                continue;
            if (skipDates.Contains(date))
                continue;

            var start = date.ToDateTime(request.TimeOfDay);
            candidates.Add((date, start));
        }

        if (candidates.Count == 0)
        {
            return Ok(new BulkGenerateResultDto());
        }

        var startTimes = candidates.Select(c => c.Start).ToList();

        var existing = await _db.Events
            .AsNoTracking()
            .Where(e => e.ClassId == request.ClassId && e.IsActive && startTimes.Contains(e.StartAt))
            .Select(e => e.StartAt)
            .ToListAsync(ct);

        var existingSet = existing.ToHashSet();

        var eventsToAdd = new List<Event>();
        var skipped = new List<DateTime>();

        foreach (var (date, start) in candidates)
        {
            if (existingSet.Contains(start))
            {
                skipped.Add(start);
                continue;
            }

            var end = request.DurationMinutes.HasValue
                ? start.AddMinutes(request.DurationMinutes.Value)
                : (DateTime?)null;

            eventsToAdd.Add(new Event
            {
                ClassId = request.ClassId,
                Type = EventType.Training,
                StartAt = start,
                EndAt = end,
                IsMandatory = request.IsMandatory,
                Title = BuildTitleFromPattern(request.TitlePattern, date),
                CreatedBy = User.GetUserId() ?? Guid.Empty,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            });
        }

        if (eventsToAdd.Count == 0)
        {
            return Ok(new BulkGenerateResultDto
            {
                CreatedCount = 0,
                Skipped = skipped
            });
        }

        await _db.Events.AddRangeAsync(eventsToAdd, ct);
        await _db.SaveChangesAsync(ct);

        if (request.IsMandatory)
        {
            foreach (var ev in eventsToAdd)
            {
                await _attendanceSyncService.EnsureMandatoryAttendanceAsync(ev.Id, request.ClassId, ev.StartAt, ct);
            }
        }

        return Ok(new BulkGenerateResultDto
        {
            CreatedCount = eventsToAdd.Count,
            Skipped = skipped
        });
    }

    private async Task<(int Id, Guid? CoachId, string Name)?> GetActiveClassInfoAsync(int classId, CancellationToken ct)
    {
        var cls = await _db.Classes
            .AsNoTracking()
            .Where(c => c.Id == classId && c.IsActive)
            .Select(c => new { c.Id, c.CoachId, c.Name })
            .FirstOrDefaultAsync(ct);

        return cls is null ? null : (cls.Id, cls.CoachId, cls.Name);
    }

    private static string? BuildTitleFromPattern(string? pattern, DateOnly date)
    {
        if (string.IsNullOrWhiteSpace(pattern))
            return null;

        return pattern.Replace("{date}", date.ToString("dd.MM.yyyy"));
    }
}
