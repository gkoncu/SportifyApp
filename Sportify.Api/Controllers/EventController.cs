using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Event;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class EventController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public EventController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // === VAR OLAN BASİT LİSTE ===
    // GET /api/Event
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Events
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ProjectTo<EventListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    // === FİLTRELİ LİSTE (ROTA ÇAKIŞMASI YOK) ===
    // GET /api/Event/search?classId=&from=&to=&type=
    [HttpGet("search")]
    public async Task<ActionResult<List<EventListDto>>> Search(
        [FromQuery] int? classId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] EventType? type,
        CancellationToken ct)
    {
        var q = _db.Events.AsNoTracking().Include(e => e.Class).AsQueryable();

        if (classId.HasValue) q = q.Where(e => e.ClassId == classId.Value);
        if (from.HasValue) q = q.Where(e => e.StartAt >= from.Value);
        if (to.HasValue) q = q.Where(e => e.StartAt <= to.Value);
        if (type.HasValue) q = q.Where(e => e.Type == type.Value);

        // Data scoping
        if (User.IsAdmin())
        {
            // tam erişim
        }
        else if (User.IsCoach())
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();
            q = q.Where(e => e.ClassId == null || (e.Class != null && e.Class.CoachId == me));
        }
        else
        {
            // Student: kendi sınıfı + kulüp (null)
            var email = User.FindFirstValue(ClaimTypes.Email);
            var studentClassId = await _db.Users
                .Where(u => u.Username == email || u.Email == email)
                .Select(u => u.ClassId)
                .FirstOrDefaultAsync(ct);

            q = q.Where(e => e.ClassId == null || (studentClassId.HasValue && e.ClassId == studentClassId.Value));
        }

        var list = await q
            .OrderBy(e => e.StartAt)
            .ProjectTo<EventListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    // GET /api/Event/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDetailDto>> GetById(int id, CancellationToken ct)
    {
        var entity = await _db.Events
            .Include(e => e.MatchDetail)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null) return NotFound();

        // Read scoping
        if (!User.IsAdmin())
        {
            if (User.IsCoach())
            {
                if (entity.ClassId != null)
                {
                    var me = User.GetUserId();
                    if (me is null) return Forbid();
                    var owns = await _db.Classes.AnyAsync(c => c.Id == entity.ClassId && c.CoachId == me, ct);
                    if (!owns) return Forbid();
                }
            }
            else
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                var studentClassId = await _db.Users
                    .Where(u => u.Username == email || u.Email == email)
                    .Select(u => u.ClassId)
                    .FirstOrDefaultAsync(ct);

                if (entity.ClassId != null && studentClassId != entity.ClassId)
                    return Forbid();
            }
        }

        var dto = _mapper.Map<EventDetailDto>(entity);
        return Ok(dto);
    }

    // POST /api/Event
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<EventDetailDto>> Create([FromBody] EventCreateDto input, CancellationToken ct)
    {
        // Coach guard
        if (User.IsCoach() && input.ClassId.HasValue)
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();
            var owns = await _db.Classes.AnyAsync(c => c.Id == input.ClassId && c.CoachId == me, ct);
            if (!owns) return Forbid();
        }

        var entity = _mapper.Map<Event>(input);
        entity.CreatedAt = DateTime.UtcNow;
        entity.CreatedBy = User.GetUserId() ?? Guid.Empty;

        await _db.Events.AddAsync(entity, ct);

        if (input.Type == EventType.Match && input.MatchDetail != null)
        {
            entity.MatchDetail = _mapper.Map<EventMatchDetail>(input.MatchDetail);
        }

        await _db.SaveChangesAsync(ct);

        // Mandatory ise yoklama seed
        if (entity.IsMandatory && entity.ClassId.HasValue)
        {
            await SeedAttendanceForClass(entity, ct);
            await _db.SaveChangesAsync(ct);
        }

        var dto = _mapper.Map<EventDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT /api/Event/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Update(int id, [FromBody] EventUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();

        var entity = await _db.Events
            .Include(e => e.MatchDetail)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (entity is null) return NotFound();

        if (User.IsCoach() && entity.ClassId.HasValue)
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();
            var owns = await _db.Classes.AnyAsync(c => c.Id == entity.ClassId && c.CoachId == me, ct);
            if (!owns) return Forbid();
        }

        // Attendance status'larını koruyoruz
        _mapper.Map(input, entity);

        if (entity.Type == EventType.Match)
        {
            if (entity.MatchDetail is null)
                entity.MatchDetail = new EventMatchDetail();
            if (input.MatchDetail != null)
                _mapper.Map(input.MatchDetail, entity.MatchDetail);
        }
        else
        {
            // Tip Match dışına döndüyse detayları silmek istersen aç:
            // entity.MatchDetail = null;
        }

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/Event/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Events.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is null) return NotFound();

        if (User.IsCoach() && entity.ClassId.HasValue)
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();
            var owns = await _db.Classes.AnyAsync(c => c.Id == entity.ClassId && c.CoachId == me, ct);
            if (!owns) return Forbid();
        }

        _db.Events.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/Event/bulk-generate
    [HttpPost("bulk-generate")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<BulkGenerateResultDto>> BulkGenerate([FromBody] BulkGenerateRequest req, CancellationToken ct)
    {
        if (User.IsCoach())
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();
            var owns = await _db.Classes.AnyAsync(c => c.Id == req.ClassId && c.CoachId == me, ct);
            if (!owns) return Forbid();
        }

        var result = new BulkGenerateResultDto();
        var created = 0;
        var n = 0;

        for (var date = req.StartDate; date <= req.EndDate; date = date.AddDays(1))
        {
            if (!req.DaysOfWeek.Contains(date.DayOfWeek)) continue;
            if (req.SkipDates?.Contains(date) == true) continue;

            var localDateTime = date.ToDateTime(req.TimeOfDay);
            var startUtc = DateTime.SpecifyKind(localDateTime, DateTimeKind.Local).ToUniversalTime();

            DateTime? endUtc = null;
            if (req.DurationMinutes.HasValue && req.DurationMinutes > 0)
                endUtc = startUtc.AddMinutes(req.DurationMinutes.Value);

            var conflict = await _db.Events.AnyAsync(e =>
                e.ClassId == req.ClassId &&
                e.StartAt == startUtc, ct);

            if (conflict)
            {
                result.Skipped.Add(startUtc);
                continue;
            }

            n++;
            var title = !string.IsNullOrWhiteSpace(req.TitlePattern)
                ? req.TitlePattern.Replace("{n}", n.ToString())
                : "Antrenman";

            var ev = new Event
            {
                ClassId = req.ClassId,
                Type = EventType.Training,
                StartAt = startUtc,
                EndAt = endUtc,
                IsMandatory = req.IsMandatory,
                Title = title,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = User.GetUserId() ?? Guid.Empty
            };

            await _db.Events.AddAsync(ev, ct);
            created++;

            if (ev.IsMandatory)
                await SeedAttendanceForClass(ev, ct);
        }

        await _db.SaveChangesAsync(ct);
        result.CreatedCount = created;
        return Ok(result);
    }

    private async Task SeedAttendanceForClass(Event ev, CancellationToken ct)
    {
        if (ev.ClassId == null) return;

        var studentIds = await _db.Users
            .Where(u => u.ClassId == ev.ClassId.Value)
            .Select(u => u.Id)
            .ToListAsync(ct);

        var existing = await _db.EventAttendances
            .Where(a => a.EventId == ev.Id)
            .Select(a => a.StudentId)
            .ToListAsync(ct);

        var toAdd = studentIds.Except(existing);
        foreach (var sid in toAdd)
        {
            _db.EventAttendances.Add(new EventAttendance
            {
                EventId = ev.Id,
                StudentId = sid,
                Status = AttendanceStatus.Unknown
            });
        }
    }
}
