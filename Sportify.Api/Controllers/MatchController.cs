using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Match;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class MatchController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public MatchController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatchListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Matches
            .AsNoTracking()
            .OrderByDescending(x => x.MatchDate)
            .ProjectTo<MatchListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MatchDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Matches
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<MatchDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<MatchDetailDto>> Create(MatchCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.Match>(input);
        _db.Matches.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<MatchDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MatchUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.Matches.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Matches.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Matches.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
