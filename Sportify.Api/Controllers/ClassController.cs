using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Class;
using Sportify.Api.Security;
using Sportify.Infrastructure.Auth;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ClassController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IUserContext _userCtx;

    public ClassController(AppDbContext db, IMapper mapper, IUserContext userCtx)
    {
        _db = db;
        _mapper = mapper;
        _userCtx = userCtx;
    }

    [HttpGet]
    [Authorize(Policy = Policies.AdminOrCoach)]
    public async Task<ActionResult<List<ClassListDto>>> Get(CancellationToken ct)
    {
        var q = _db.Classes.AsNoTracking().AsQueryable();

        if (_userCtx.IsCoach(User))
        {
            var me = _userCtx.GetUserIdAsGuid(User);
            if (!me.HasValue) return Forbid();
            q = q.Where(c => c.CoachId == me.Value);
        }

        var list = await q
            .OrderBy(c => c.Name)
            .ProjectTo<ClassListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
    public async Task<ActionResult<ClassDetailDto>> GetById(int id, CancellationToken ct)
    {
        var q = _db.Classes.AsNoTracking().Where(c => c.Id == id);

        if (_userCtx.IsCoach(User))
        {
            var me = _userCtx.GetUserIdAsGuid(User);
            if (!me.HasValue) return Forbid();
            q = q.Where(c => c.CoachId == me.Value);
        }

        var dto = await q
            .ProjectTo<ClassDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [HttpGet("by-coach/{coachId:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<List<ClassListDto>>> GetByCoach(Guid coachId, CancellationToken ct)
    {
        var list = await _db.Classes
            .AsNoTracking()
            .Where(c => c.CoachId == coachId)
            .OrderBy(c => c.Name)
            .ProjectTo<ClassListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("unassigned")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<List<ClassListDto>>> GetUnassigned(CancellationToken ct)
    {
        var list = await _db.Classes
            .AsNoTracking()
            .Where(c => c.CoachId == null)
            .OrderBy(c => c.Name)
            .ProjectTo<ClassListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<int>> Create(ClassCreateDto dto, CancellationToken ct)
    {
        var entity = _mapper.Map<Sportify.Domain.Entities.ClassEntity>(dto);

        var isNameUnique = !await _db.Classes.AnyAsync(c => c.Name == entity.Name, ct);
        if (!isNameUnique)
            return BadRequest(new { error = "Aynı isimde bir sınıf zaten mevcut." });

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

        var nameTaken = await _db.Classes
            .AnyAsync(c => c.Id != id && c.Name == dto.Name, ct);
        if (nameTaken)
            return BadRequest(new { error = "Aynı isimde bir sınıf zaten mevcut." });

        _mapper.Map(dto, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPut("{id:int}/coach")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> AssignCoach(int id, [FromBody] AssignCoachRequest body, CancellationToken ct)
    {
        var entity = await _db.Classes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.CoachId = body.CoachId;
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

public sealed class AssignCoachRequest
{
    public Guid? CoachId { get; set; }
}
