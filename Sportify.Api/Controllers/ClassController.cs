using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Class;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class ClassController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public ClassController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Classes
            .AsNoTracking()
            .ProjectTo<ClassListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    // GET api/Class/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Classes
            .AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectTo<ClassDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        if (dto is null) return NotFound();
        return Ok(dto);
    }

    // POST api/Class
    [HttpPost]
    public async Task<ActionResult<ClassDetailDto>> Create([FromBody] ClassCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.ClassEntity>(input);

        _db.Classes.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<ClassDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT api/Class/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClassUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();

        var entity = await _db.Classes.FindAsync([id], ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    // DELETE api/Class/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Classes.FindAsync([id], ct);
        if (entity is null) return NotFound();

        _db.Classes.Remove(entity);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}
