using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Progress;
using Sportify.Api.Security;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProgressController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IUserContext _userCtx;

    public ProgressController(AppDbContext db, IMapper mapper, IUserContext userCtx)
    {
        _db = db;
        _mapper = mapper;
        _userCtx = userCtx;
    }

    // GET /api/Progress
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProgressListDto>>> GetAll(CancellationToken ct)
    {
        IQueryable<Domain.Entities.Progress> q = _db.Progresses.AsNoTracking();

        if (_userCtx.IsAdmin(User))
        {
        }
        else if (_userCtx.IsStudent(User))
        {
            var sid = await _userCtx.GetCurrentStudentIdAsync(User, ct);
            if (!sid.HasValue) return Forbid();
            q = q.Where(p => p.StudentId == sid.Value);
        }
        else if (_userCtx.IsCoach(User))
        {
            var coachId = _userCtx.GetUserIdAsGuid(User);
            if (!coachId.HasValue) return Forbid();

            q = _userCtx.FilterByCoach(q, p => p.StudentId, coachId.Value);
        }
        else
        {
            return Forbid();
        }

        var list = await q.OrderByDescending(x => x.Date)
                          .ProjectTo<ProgressListDto>(_mapper.ConfigurationProvider)
                          .ToListAsync(ct);

        return Ok(list);
    }

    // GET /api/Progress/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProgressDetailDto>> GetById(int id, CancellationToken ct)
    {
        var entity = await _db.Progresses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await _userCtx.CanAccessStudentAsync(User, entity.StudentId, ct))
            return Forbid();

        var dto = _mapper.Map<ProgressDetailDto>(entity);
        return Ok(dto);
    }

    // POST /api/Progress
    [HttpPost]
    public async Task<ActionResult<ProgressDetailDto>> Create(ProgressCreateDto input, CancellationToken ct)
    {
        if (!await _userCtx.CanAccessStudentAsync(User, input.StudentId, ct))
            return Forbid();

        var entity = _mapper.Map<Domain.Entities.Progress>(input);
        _db.Progresses.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<ProgressDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT /api/Progress/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProgressUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();

        var entity = await _db.Progresses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await _userCtx.CanAccessStudentAsync(User, entity.StudentId, ct))
            return Forbid();

        if (input.StudentId != entity.StudentId)
            return BadRequest("StudentId değiştirilemez.");

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/Progress/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Progresses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await _userCtx.CanAccessStudentAsync(User, entity.StudentId, ct))
            return Forbid();

        _db.Progresses.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
