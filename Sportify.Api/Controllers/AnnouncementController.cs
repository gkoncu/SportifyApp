using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Announcement;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AnnouncementController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public AnnouncementController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    private bool IsCoach() => User.IsInRole(RoleNames.Coach);
    private Guid? CurrentUserId()
    {
        var s = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(s, out var g) ? g : null;
    }

    [HttpGet]
    public async Task<ActionResult<List<AnnouncementListDto>>> Get(CancellationToken ct)
    {
        var q = _db.Announcements.AsNoTracking().Where(a => a.IsActive);

        if (IsCoach())
        {
            var me = CurrentUserId();
            if (me is null) return Forbid();

            var myClassIds = await _db.Classes
                .AsNoTracking()
                .Where(c => c.CoachId == me)
                .Select(c => c.Id)
                .ToListAsync(ct);

            q = q.Where(a => a.ClassId == null || myClassIds.Contains(a.ClassId.Value));
        }

        var list = await q
            .OrderByDescending(a => a.Date)
            .Include(a => a.Class)
            .ProjectTo<AnnouncementListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AnnouncementListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Announcements
            .AsNoTracking()
            .OrderByDescending(a => a.Id)
            .ProjectTo<AnnouncementListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnnouncementDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Announcements
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<AnnouncementDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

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
