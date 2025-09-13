using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Announcement;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AnnouncementController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public AnnouncementController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // GET api/Announcement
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

    // GET api/Announcement/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnnouncementDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Announcements
            .AsNoTracking()
            .Where(a => a.Id == id)
            .ProjectTo<AnnouncementDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        if (dto is null) return NotFound();
        return Ok(dto);
    }

    // POST api/Announcement
    [HttpPost]
    public async Task<ActionResult<AnnouncementDetailDto>> Create([FromBody] AnnouncementCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.Announcement>(input);

        _db.Announcements.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<AnnouncementDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT api/Announcement/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AnnouncementUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();

        var entity = await _db.Announcements.FindAsync([id], ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    // DELETE api/Announcement/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Announcements.FindAsync([id], ct);
        if (entity is null) return NotFound();

        _db.Announcements.Remove(entity);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}
