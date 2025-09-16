using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Attendance;
using Sportify.Api.DTOs.User;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AttendanceController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public AttendanceController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttendanceListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Set<Attendance>()
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ProjectTo<AttendanceListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AttendanceDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Set<Attendance>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<AttendanceDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDetailDto>> Create(AttendanceCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Attendance>(input);
        _db.Set<Attendance>().Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<AttendanceDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AttendanceUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.Set<Attendance>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Set<Attendance>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Set<Attendance>().Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("mark")]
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

    [HttpGet("students/{classId:int}")]
    public async Task<ActionResult<IEnumerable<UserMiniDto>>> GetStudentsForClass(int classId, CancellationToken ct)
    {
        var list = await _db.Users
            .AsNoTracking()
            .Where(u => u.ClassId == classId)
            .OrderBy(u => u.Username)
            .Select(u => new UserMiniDto
            {
                Id = u.Id,
                DisplayName = string.IsNullOrWhiteSpace(u.Username) ? u.Email : u.Username,
                ClassId = u.ClassId
            })
            .ToListAsync(ct);

        return Ok(list);
    }
}
