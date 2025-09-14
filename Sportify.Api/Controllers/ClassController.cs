using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Class;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ClassController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public ClassController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Classes
            .AsNoTracking()
            .ProjectTo<ClassListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Classes
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<ClassDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ClassDetailDto>> Create(ClassCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.ClassEntity>(input);
        _db.Classes.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<ClassDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClassUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.Classes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Classes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Classes.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
