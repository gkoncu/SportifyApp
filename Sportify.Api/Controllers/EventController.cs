using AutoMapper;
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
    private readonly IMapper _mapper;

    public EventController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<EventListItemDto>>> Search([FromQuery] int? classId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int? type, CancellationToken ct)
    {
        var q = _db.Events.AsNoTracking().Where(e => e.IsActive);

        if (classId.HasValue) q = q.Where(e => e.ClassId == classId.Value);
        if (from.HasValue) q = q.Where(e => e.StartAt >= from.Value);
        if (to.HasValue) q = q.Where(e => e.StartAt <= to.Value);
        if (type.HasValue) q = q.Where(e => (int)e.Type == type.Value);

        var list = await q
            .OrderBy(e => e.StartAt)
            .Select(e => new EventListItemDto
            {
                Id = e.Id,
                ClassId = e.ClassId,
                Type = e.Type,
                StartAt = e.StartAt,
                EndAt = e.EndAt,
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

        if (e == null) return NotFound();

        var dto = _mapper.Map<EventDetailDto>(e);
        return Ok(dto);
    }

    // POST /api/Event
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<EventDetailDto>> Create([FromBody] CreateEventRequest input, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var entity = _mapper.Map<Event>(input);
        entity.CreatedAt = DateTime.UtcNow;
        entity.CreatedBy = User.GetUserId() ?? Guid.Empty;
        entity.IsActive = true;

        _db.Events.Add(entity);
        await _db.SaveChangesAsync(ct);

        if (entity.IsMandatory && entity.ClassId.HasValue && entity.StartAt.Date == DateTime.UtcNow.Date)
        {
            var studentIds = await _db.Classes
                .AsNoTracking()
                .Where(c => c.Id == entity.ClassId.Value && c.IsActive)
                .SelectMany(c => c.Students.Where(u => u.IsActive).Select(u => u.Id))
                .ToListAsync(ct);

            if (studentIds.Count > 0)
            {
                var exists = await _db.Attendances
                    .AsNoTracking()
                    .Where(a => a.EventId == entity.Id)
                    .Select(a => a.StudentId)
                    .ToListAsync(ct);

                var missing = studentIds.Except(exists).ToList();
                if (missing.Count > 0)
                {
                    foreach (var sid in missing)
                    {
                        _db.Attendances.Add(new Attendance
                        {
                            EventId = entity.Id,
                            StudentId = sid,
                            Status = AttendanceStatus.Unknown,
                            RecordedBy = null,
                            RecordedAt = null,
                            EventDateUtcSnapshot = entity.StartAt,
                            ClassIdSnapshot = entity.ClassId
                        });
                    }
                    await _db.SaveChangesAsync(ct);
                }
            }
        }
        // ---------------------------------------------------------------

        var dto = _mapper.Map<EventDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT /api/Event/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEventRequest input, CancellationToken ct)
    {
        var entity = await _db.Events.Include(e => e.MatchDetail).FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity == null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/Event/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Events.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity == null) return NotFound();

        _db.Events.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
