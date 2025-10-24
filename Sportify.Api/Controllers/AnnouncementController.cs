using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Announcement;
using Sportify.Api.Security;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AnnouncementController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IUserContext _userCtx;

    public AnnouncementController(AppDbContext db, IMapper mapper, IUserContext userCtx)
    {
        _db = db;
        _mapper = mapper;
        _userCtx = userCtx;
    }

    // GET /api/Announcement
    [HttpGet]
    public async Task<ActionResult<List<AnnouncementListDto>>> Get(CancellationToken ct)
    {
        var q = _db.Announcements
                   .AsNoTracking()
                   .Where(a => a.IsActive)
                   .AsQueryable();

        if (_userCtx.IsAdmin(User))
        {
        }
        else if (_userCtx.IsCoach(User))
        {
            var coachId = _userCtx.GetUserIdAsGuid(User);
            if (!coachId.HasValue) return Forbid();

            var myClassIds = await _db.Classes.AsNoTracking()
                                  .Where(c => c.CoachId == coachId.Value)
                                  .Select(c => c.Id)
                                  .ToListAsync(ct);

            q = q.Where(a => a.ClassId == null || (a.ClassId.HasValue && myClassIds.Contains(a.ClassId.Value)));
        }
        else if (_userCtx.IsStudent(User))
        {
            var sid = await _userCtx.GetCurrentStudentIdAsync(User, ct);
            if (!sid.HasValue) return Forbid();

            var studentClassId = await _db.Students.AsNoTracking()
                                      .Where(s => s.Id == sid.Value)
                                      .Select(s => s.ClassId)
                                      .FirstOrDefaultAsync(ct);

            if (studentClassId.HasValue)
                q = q.Where(a => a.ClassId == null || a.ClassId == studentClassId.Value);
            else
                q = q.Where(a => a.ClassId == null);
        }
        else
        {
            return Forbid();
        }

        var list = await q
            .OrderByDescending(a => a.Date)
            .Include(a => a.Class)
            .ProjectTo<AnnouncementListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    // GET /api/Announcement/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnnouncementDetailDto>> GetById(int id, CancellationToken ct)
    {
        var entity = await _db.Announcements
            .AsNoTracking()
            .Include(a => a.Class)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null) return NotFound();

        if (_userCtx.IsAdmin(User))
        {
        }
        else if (_userCtx.IsCoach(User))
        {
            if (entity.ClassId.HasValue)
            {
                var can = await _userCtx.CanAccessClassAsync(User, entity.ClassId.Value, ct);
                if (!can) return Forbid();
            }
        }
        else if (_userCtx.IsStudent(User))
        {
            if (entity.ClassId.HasValue)
            {
                var sid = await _userCtx.GetCurrentStudentIdAsync(User, ct);
                if (!sid.HasValue) return Forbid();

                var myClassId = await _db.Students.AsNoTracking()
                                   .Where(s => s.Id == sid.Value)
                                   .Select(s => s.ClassId)
                                   .FirstOrDefaultAsync(ct);

                if (!myClassId.HasValue || myClassId.Value != entity.ClassId.Value)
                    return Forbid();
            }
        }
        else
        {
            return Forbid();
        }

        var dto = _mapper.Map<AnnouncementDetailDto>(entity);
        return Ok(dto);
    }

    // POST /api/Announcement
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public async Task<ActionResult<AnnouncementDetailDto>> Create(AnnouncementCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.Announcement>(input);
        _db.Announcements.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<AnnouncementDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT /api/Announcement/{id}
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AnnouncementUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();

        var entity = await _db.Announcements.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/Announcement/{id}
    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Announcements.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Announcements.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
