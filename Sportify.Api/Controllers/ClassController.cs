using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Class;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
public sealed class ClassController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public ClassController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private bool IsCoach() => User.IsInRole(RoleNames.Coach);
    private Guid? CurrentUserId()
    {
        var s = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(s, out var g) ? g : null;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClassListDto>>> Get(CancellationToken ct)
    {
        var q = _db.Classes.AsNoTracking();

        if (IsCoach())
        {
            var me = CurrentUserId();
            if (me is null) return Forbid();

            q = q.Where(c => c.CoachId == me);
        }

        var list = await q
            .OrderBy(c => c.Name)
            .ProjectTo<ClassListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassDetailDto>> GetById(int id, CancellationToken ct)
    {
        var q = _db.Classes.AsNoTracking().Where(c => c.Id == id);

        if (IsCoach())
        {
            var me = CurrentUserId();
            if (me is null) return Forbid();
            q = q.Where(c => c.CoachId == me);
        }

        var dto = await q.ProjectTo<ClassDetailDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync(ct);
        if (dto is null)
            return NotFound();

        return Ok(dto);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<int>> Create(ClassCreateDto dto, CancellationToken ct)
    {
        var entity = _mapper.Map<Sportify.Domain.Entities.ClassEntity>(dto);
        _db.Classes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.Id);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Update(int id, ClassUpdateDto dto, CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest();

        var entity = await _db.Classes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(dto, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Classes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Classes.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
