using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.User;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) { _db = db; }

    private bool IsCoach() => User.IsInRole(RoleNames.Coach);
    private Guid? CurrentUserId()
    {
        var s = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(s, out var g) ? g : (Guid?)null;
    }

    [HttpGet("by-class/{classId:int}")]
    public async Task<ActionResult<List<UserMiniDto>>> GetByClass(int classId, CancellationToken ct)
    {
        var cls = await _db.Classes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == classId, ct);
        if (cls is null) return NotFound();

        if (IsCoach())
        {
            var me = CurrentUserId();
            if (me is null) return Forbid();
            if (cls.CoachId != me) return Forbid();
        }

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
