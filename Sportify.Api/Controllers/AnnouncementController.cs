using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class AnnouncementController (AppDbContext _dbContext) : ControllerBase
{
    private static readonly List<Announcement> _announcements = new();

    // id üretimini db ye ver!
    private static int _nextId = 1;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var announcements = await _dbContext.Announcements
            .OrderByDescending(a => a.Date)
            .ToListAsync();

        return Ok(announcements);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Announcement announcement)
    {
        announcement.Date = DateTime.UtcNow;

        _dbContext.Announcements.Add(announcement);
        await _dbContext.SaveChangesAsync();

        return Ok(announcement);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _dbContext.Announcements.FindAsync(id);
        if (existing == null)
            return NotFound();

        _dbContext.Announcements.Remove(existing);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}

