using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Event;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class EventController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public EventController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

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
}
