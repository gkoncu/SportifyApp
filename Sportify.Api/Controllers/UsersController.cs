using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.User;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) { _db = db; }

    // GET: /api/Users/by-class/5
    [HttpGet("by-class/{classId:int}")]
    public async Task<ActionResult<IEnumerable<UserMiniDto>>> GetByClass(int classId, CancellationToken ct)
    {
        var list = await _db.Users
            .AsNoTracking()
            .Where(u => u.ClassId == classId)
            .OrderBy(u => u.Username)
            .Select(u => new UserMiniDto
            {
                Id = u.Id,
                DisplayName = string.IsNullOrWhiteSpace(u.Username) ? u.Email : u.Username,
                ClassId = u.ClassId
            })
            .ToListAsync(ct);

        return Ok(list);
    }
}
