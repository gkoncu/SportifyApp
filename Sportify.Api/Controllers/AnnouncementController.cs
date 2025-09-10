using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using Sportify.Domain.Entities;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class AnnouncementController(AppDbContext db) : ControllerBase
{
    public sealed class AnnouncementListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime Date { get; set; }
        public bool IsActive { get; set; }
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
    }

    public sealed class AnnouncementUpsertDto
    {
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime Date { get; set; }
        public bool IsActive { get; set; }
        public int? ClassId { get; set; }
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? classId)
    {
        var q = db.Announcements
                  .Include(a => a.Class)
                  .AsQueryable();

        if (classId.HasValue)
            q = q.Where(a => a.ClassId == classId.Value);

        var list = await q.OrderByDescending(a => a.Date)
                          .Select(a => new AnnouncementListItemDto
                          {
                              Id = a.Id,
                              Title = a.Title,
                              Content = a.Content,
                              Date = a.Date,
                              IsActive = a.IsActive,
                              ClassId = a.ClassId,
                              ClassName = a.Class != null ? a.Class.Name : null
                          })
                          .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var a = await db.Announcements.Include(x => x.Class).FirstOrDefaultAsync(x => x.Id == id);
        if (a == null) return NotFound();

        return Ok(new AnnouncementListItemDto
        {
            Id = a.Id,
            Title = a.Title,
            Content = a.Content,
            Date = a.Date,
            IsActive = a.IsActive,
            ClassId = a.ClassId,
            ClassName = a.Class?.Name
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AnnouncementUpsertDto dto)
    {
        var e = new Announcement
        {
            Title = dto.Title,
            Content = dto.Content,
            Date = dto.Date,
            IsActive = dto.IsActive,
            ClassId = dto.ClassId
        };

        db.Announcements.Add(e);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = e.Id }, new { id = e.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AnnouncementUpsertDto dto)
    {
        var e = await db.Announcements.FindAsync(id);
        if (e == null) return NotFound();

        e.Title = dto.Title;
        e.Content = dto.Content;
        e.Date = dto.Date;
        e.IsActive = dto.IsActive;
        e.ClassId = dto.ClassId;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await db.Announcements.FindAsync(id);
        if (e == null) return NotFound();

        db.Announcements.Remove(e);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
