using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Progress;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProgressController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public ProgressController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProgressListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Progresses
            .AsNoTracking()
            .OrderByDescending(x => x.Date)
            .ProjectTo<ProgressListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProgressDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Progresses
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<ProgressDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ProgressDetailDto>> Create(ProgressCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.Progress>(input);
        _db.Progresses.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<ProgressDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProgressUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.Progresses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Progresses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Progresses.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
