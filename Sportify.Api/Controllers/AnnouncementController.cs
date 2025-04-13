using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sportify.Domain.Entities;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class AnnouncementController : ControllerBase
{
    private static readonly List<Announcement> _announcements = new();

    // id üretimini db ye ver!
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_announcements.OrderByDescending(a => a.Date));
    }

    [HttpPost]
    public IActionResult Create([FromBody] Announcement announcement)
    {
        announcement.Id = _nextId++;
        announcement.Date = DateTime.UtcNow;
        _announcements.Add(announcement);
        return Ok(announcement);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _announcements.FirstOrDefault(a => a.Id == id);
        if (existing == null)
            return NotFound();

        _announcements.Remove(existing);
        return NoContent();
    }
}

