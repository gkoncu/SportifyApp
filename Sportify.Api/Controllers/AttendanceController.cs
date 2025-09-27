using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Attendance;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
using Sportify.Shared.Constants;
using System.Security.Claims;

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
        _db = db; _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttendanceListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Attendances
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ProjectTo<AttendanceListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AttendanceDetailDto>> GetById(int id, CancellationToken ct)
    {
        var entity = await _db.Attendances.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var dto = _mapper.Map<AttendanceDetailDto>(entity);
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDetailDto>> Create(AttendanceCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Attendance>(input);
        _db.Attendances.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<AttendanceDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AttendanceUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();

        var entity = await _db.Attendances.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Attendances.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Attendances.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DTO: AttendanceMarkDto { ClassId, DateUtc?, List<int> PresentIds }
    [HttpPost("mark")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> Mark([FromBody] AttendanceMarkDto model, CancellationToken ct)
    {
        var day = (model.DateUtc ?? DateTime.UtcNow.Date).Date;
        var dayStart = day;
        var dayEnd = day.AddDays(1);

        var studentIds = await _db.Users
            .Where(u => u.ClassId == model.ClassId)
            .Select(u => u.Id)
            .ToListAsync(ct);

        var existing = await _db.Attendances
            .Where(a => a.ClassId == model.ClassId && a.DateUtc >= dayStart && a.DateUtc < dayEnd)
            .ToListAsync(ct);

        foreach (var sid in studentIds)
        {
            var present = model.PresentIds.Contains(sid);
            var att = existing.FirstOrDefault(a => a.StudentId == sid);
            if (att is null)
            {
                _db.Attendances.Add(new Attendance
                {
                    ClassId = model.ClassId,
                    StudentId = sid,
                    DateUtc = dayStart,
                    Present = present
                });
            }
            else
            {
                att.Present = present;
            }
        }

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // GET /api/Attendance/event/{eventId}
    [HttpGet("event/{eventId:int}")]
    public async Task<ActionResult<EventAttendanceListDto>> GetByEvent(int eventId, CancellationToken ct)
    {
        var ev = await _db.Events.AsNoTracking()
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.Id == eventId, ct);
        if (ev == null) return NotFound();

        if (!User.IsAdmin())
        {
            if (User.IsCoach())
            {
                if (ev.ClassId != null)
                {
                    var me = User.GetUserId();
                    if (me is null) return Forbid();
                    var owns = await _db.Classes.AnyAsync(c => c.Id == ev.ClassId && c.CoachId == me, ct);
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

                if (ev.ClassId != null && studentClassId != ev.ClassId)
                    return Forbid();
            }
        }

        // Lazy-seed
        if (ev.IsMandatory && ev.ClassId != null)
        {
            await LazySeedMissingAttendance(ev, ct);
        }

        var items = await _db.EventAttendances
            .Where(a => a.EventId == eventId)
            .Join(_db.Users,
                  a => a.StudentId,
                  u => u.Id,
                  (a, u) => new EventAttendanceItemDto
                  {
                      StudentId = a.StudentId,
                      StudentName = u.StudentName ?? u.Username ?? $"#{u.Id}",
                      Status = a.Status,
                      Note = a.Note
                  })
            .OrderBy(x => x.StudentName)
            .ToListAsync(ct);

        return Ok(new EventAttendanceListDto
        {
            EventId = eventId,
            ClassId = ev.ClassId,
            Items = items
        });
    }

    // PUT /api/Attendance/event/{eventId}
    [HttpPut("event/{eventId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<IActionResult> UpdateByEvent(int eventId, [FromBody] UpdateEventAttendanceRequest req, CancellationToken ct)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId, ct);
        if (ev == null) return NotFound();

        if (User.IsCoach() && ev.ClassId.HasValue)
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();
            var owns = await _db.Classes.AnyAsync(c => c.Id == ev.ClassId && c.CoachId == me, ct);
            if (!owns) return Forbid();
        }

        var map = await _db.EventAttendances
            .Where(a => a.EventId == eventId)
            .ToDictionaryAsync(a => a.StudentId, ct);

        foreach (var item in req.Items)
        {
            if (!map.TryGetValue(item.StudentId, out var row))
            {
                row = new EventAttendance
                {
                    EventId = eventId,
                    StudentId = item.StudentId
                };
                _db.EventAttendances.Add(row);
            }

            row.Status = item.Status;
            row.Note = item.Note;
            row.RecordedBy = User.GetUserId();
            row.RecordedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task LazySeedMissingAttendance(Event ev, CancellationToken ct)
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

        await _db.SaveChangesAsync(ct);
    }
}
