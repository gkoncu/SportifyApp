using AutoMapper;
using AutoMapper.QueryableExtensions;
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
    private readonly IMapper _mapper;
    private readonly ICurrentUser _current;
    public EventController(AppDbContext db, IMapper mapper, ICurrentUser current) { _db = db; _mapper = mapper; _current = current; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Set<Event>()
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ProjectTo<EventListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Set<Event>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<EventDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<EventDetailDto>> Create(EventCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Event>(input);
        _db.Set<Event>().Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<EventDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EventUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.Set<Event>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Set<Event>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Set<Event>().Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<List<EventListItemDto>>> List(
        [FromQuery] int? classId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] EventType? type,
        CancellationToken ct)
    {
        var q = _db.Events.AsNoTracking().AsQueryable();

        if (classId.HasValue)
            q = q.Where(e => e.ClassId == classId.Value);
        if (from.HasValue)
            q = q.Where(e => e.StartAt >= from.Value);
        if (to.HasValue)
            q = q.Where(e => e.StartAt <= to.Value);
        if (type.HasValue)
            q = q.Where(e => e.Type == type.Value);

        // Yetki filtresi
        if (_current.IsAdmin)
        {
            // hepsi
        }
        else if (_current.IsCoach)
        {
            // Coach: kendi sınıfları + genel (ClassId=null)
            // TODO: Class.CoachId alan adı projene göre değişebilir
            var uid = _current.UserId ?? Guid.Empty;
            q = q.Where(e => e.ClassId == null || (e.Class != null && e.Class.CoachId == uid));
        }
        else
        {
            // Student: kendi sınıfları + genel
            // TODO: Öğrencinin sınıf üyeliklerini bul. Aşağıdaki örnek ClassStudents join tablosunu varsayıyor.
            var studentIntId = await _db.Users
                .Where(u => u.Guid == _current.UserId) // Kullanıcı Guid -> int Id eşlemesi projene göre
                .Select(u => u.Id)
                .FirstOrDefaultAsync(ct);

            var studentClassIds = await _db.ClassStudents
                .Where(cs => cs.StudentId == studentIntId)
                .Select(cs => cs.ClassId)
                .ToListAsync(ct);

            q = q.Where(e => e.ClassId == null || (e.ClassId != null && studentClassIds.Contains(e.ClassId.Value)));
        }

        var list = await q
            .OrderBy(e => e.StartAt)
            .ProjectTo<EventListItemDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    // GET /api/Event/{eventId}
    [HttpGet("{eventId:int}")]
    public async Task<ActionResult<EventDetailDto>> Get(int eventId, CancellationToken ct)
    {
        var entity = await _db.Events
            .Include(e => e.MatchDetail)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventId, ct);

        if (entity == null) return NotFound();

        // read guard (Coach/Student görünürlük)
        if (!_current.IsAdmin)
        {
            if (_current.IsCoach)
            {
                if (entity.ClassId != null)
                {
                    var uid = _current.UserId ?? Guid.Empty;
                    var owns = await _db.Classes
                        .AnyAsync(c => c.Id == entity.ClassId && c.CoachId == uid, ct);
                    if (!owns) return Forbid();
                }
            }
            else
            {
                // Student: kendi sınıfı mı + genel mi
                var studentIntId = await _db.Users
                    .Where(u => u.Guid == _current.UserId)
                    .Select(u => u.Id)
                    .FirstOrDefaultAsync(ct);

                if (entity.ClassId != null)
                {
                    var inClass = await _db.ClassStudents
                        .AnyAsync(cs => cs.ClassId == entity.ClassId && cs.StudentId == studentIntId, ct);
                    if (!inClass) return Forbid();
                }
            }
        }

        var dto = _mapper.Map<EventDetailDto>(entity);
        return Ok(dto);
    }

    // POST /api/Event (Admin + Coach(own class))
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<int>> Create([FromBody] CreateEventRequest req, CancellationToken ct)
    {
        // Coach guard
        if (_current.IsCoach && req.ClassId.HasValue)
        {
            var owns = await CoachOwnsClass(req.ClassId.Value, ct);
            if (!owns) return Forbid();
        }

        var entity = _mapper.Map<Event>(req);
        entity.CreatedAt = DateTime.UtcNow;
        entity.CreatedBy = _current.UserId ?? Guid.Empty;

        await _db.Events.AddAsync(entity, ct);

        // Match detail
        if (req.Type == EventType.Match && req.MatchDetail != null)
        {
            entity.MatchDetail = _mapper.Map<EventMatchDetail>(req.MatchDetail);
        }

        await _db.SaveChangesAsync(ct);

        // Mandatory ise seed
        if (entity.IsMandatory && entity.ClassId.HasValue)
        {
            await SeedAttendanceForClass(entity, ct);
        }

        return CreatedAtAction(nameof(Get), new { eventId = entity.Id }, entity.Id);
    }

    // PUT /api/Event/{eventId}
    [HttpPut("{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Update(int eventId, [FromBody] UpdateEventRequest req, CancellationToken ct)
    {
        var entity = await _db.Events
            .Include(e => e.MatchDetail)
            .FirstOrDefaultAsync(e => e.Id == eventId, ct);

        if (entity == null) return NotFound();

        // Coach guard
        if (_current.IsCoach && entity.ClassId.HasValue)
        {
            var owns = await CoachOwnsClass(entity.ClassId.Value, ct);
            if (!owns) return Forbid();
        }

        // Mevcut attendance status'larını KORUYORUZ (hiç dokunma)
        _mapper.Map(req, entity);

        // Match detail upsert
        if ((req.Type ?? entity.Type) == EventType.Match)
        {
            if (entity.MatchDetail == null)
                entity.MatchDetail = new EventMatchDetail();

            if (req.MatchDetail != null)
                _mapper.Map(req.MatchDetail, entity.MatchDetail);
        }
        else
        {
            // tip değiştiyse match detail temizleyebiliriz (opsiyon)
            // entity.MatchDetail = null;
        }

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/Event/{eventId}
    [HttpDelete("{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Delete(int eventId, CancellationToken ct)
    {
        var entity = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId, ct);
        if (entity == null) return NotFound();

        if (_current.IsCoach && entity.ClassId.HasValue)
        {
            var owns = await CoachOwnsClass(entity.ClassId.Value, ct);
            if (!owns) return Forbid();
        }

        _db.Events.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("bulk-generate")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<BulkGenerateResultDto>> BulkGenerate([FromBody] BulkGenerateRequest req, CancellationToken ct)
    {
        if (_current.IsCoach)
        {
            var owns = await CoachOwnsClass(req.ClassId, ct);
            if (!owns) return Forbid();
        }

        var result = new BulkGenerateResultDto();
        var counter = 0;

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
                CreatedBy = _current.UserId ?? Guid.Empty
            };

            await _db.Events.AddAsync(ev, ct);
            counter++;

            if (ev.IsMandatory)
                await SeedAttendanceForClass(ev, ct);
        }

        await _db.SaveChangesAsync(ct);
        result.CreatedCount = counter;
        return Ok(result);
    }

    private async Task<bool> CoachOwnsClass(int classId, CancellationToken ct)
    {
        var uid = _current.UserId ?? Guid.Empty;
        return await _db.Classes.AnyAsync(c => c.Id == classId && c.CoachId == uid, ct);
    }

    private async Task SeedAttendanceForClass(Event ev, CancellationToken ct)
    {
        if (ev.ClassId == null) return;

        // Sınıftaki aktif öğrenciler (tablo adlarını projene göre uyarlayın)
        var studentIds = await _db.ClassStudents
            .Where(cs => cs.ClassId == ev.ClassId.Value)
            .Select(cs => cs.StudentId)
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
