using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Attendance;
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
}
