using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class AnnouncementController (AppDbContext _dbContext) : ControllerBase
{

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

