using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Account;
using Sportify.Api.Identity;
using Sportify.Api.Security;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AccountsController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly AppDbContext _db;
    private readonly IUserContext _userCtx;

    public AccountsController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        AppDbContext db,
        IUserContext userCtx)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _db = db;
        _userCtx = userCtx;
    }

    [HttpGet("me")]
    public async Task<ActionResult<AccountProfileDto>> Me(CancellationToken ct)
    {
        var meId = _userCtx.GetUserIdAsGuid(User);
        if (!meId.HasValue) return Unauthorized();

        var u = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == meId.Value, ct);
        if (u is null) return NotFound();

        var rs = await _userManager.GetRolesAsync(u);
        return Ok(new AccountProfileDto
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email ?? "",
            PhoneNumber = u.PhoneNumber,
            PhotoUrl = u.PhotoUrl,
            Roles = rs.ToArray()
        });
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Coach)]
    public async Task<ActionResult<AccountProfileDto>> Get(Guid id, CancellationToken ct)
    {
        var isAdmin = _userCtx.IsAdmin(User);
        var meId = _userCtx.GetUserIdAsGuid(User);

        if (!isAdmin && (!meId.HasValue || meId.Value != id))
            return Forbid();

        var u = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (u is null) return NotFound();

        var rs = await _userManager.GetRolesAsync(u);
        return Ok(new AccountProfileDto
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email ?? "",
            PhoneNumber = u.PhoneNumber,
            PhotoUrl = u.PhotoUrl,
            Roles = rs.ToArray()
        });
    }

    [HttpGet]
    public async Task<ActionResult<List<AccountListItemDto>>> Get([FromQuery] string? role, CancellationToken ct)
    {
        List<ApplicationUser> users;
        if (!string.IsNullOrWhiteSpace(role))
        {
            users = (await _userManager.GetUsersInRoleAsync(role.Trim().ToLower()))!.ToList();
        }
        else
        {
            users = await _userManager.Users.ToListAsync(ct);
        }

        var list = users
            .Select(u => new AccountListItemDto
            {
                Id = u.Id,
                Username = u.UserName ?? "",
                Email = u.Email ?? "",
                PhoneNumber = u.PhoneNumber,
                PhotoUrl = u.PhotoUrl
            })
            .OrderBy(u => u.Username)
            .ToList();

        return Ok(list);
    }

    [HttpPut("profile")]
    [HttpPut("profile/{id:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateStudentRequest dto,
        [FromRoute] int? id,
        [FromServices] AutoMapper.IMapper mapper,
        [FromServices] AppDbContext db,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        int? targetId = id;

        if (!targetId.HasValue)
        {
            var sid = await _userCtx.GetCurrentStudentIdAsync(User, ct);
            if (!sid.HasValue) return Unauthorized();
            targetId = sid.Value;
        }
        else
        {
            if (!(_userCtx.IsAdmin(User) || _userCtx.IsCoach(User)))
                return Forbid();
        }

        var student = await db.Students
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.Id == targetId.Value, ct);
        if (student is null) return NotFound();

        if (_userCtx.IsCoach(User) && id.HasValue)
        {
            var coachId = _userCtx.GetUserIdAsGuid(User);
            if (!coachId.HasValue || student.Class == null || student.Class.CoachId != coachId.Value)
                return Forbid();
        }

        mapper.Map(dto, student);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var me = _userCtx.GetUserIdAsGuid(User);
        if (me.HasValue && me.Value == id)
            return BadRequest(new { error = "Kendi admin hesabınızı silemezsiniz." });

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        var roleSet = roles.Select(r => r.ToLower()).ToHashSet();

        if (!roleSet.Contains(RoleNames.Admin) && !roleSet.Contains(RoleNames.Coach))
            return BadRequest(new { error = "Bu uçla yalnız admin/coach silinebilir." });

        if (roleSet.Contains(RoleNames.Admin))
        {
            var admins = await _userManager.GetUsersInRoleAsync(RoleNames.Admin);
            var remaining = admins.Count(x => x.Id != id);
            if (remaining <= 0)
                return BadRequest(new { error = "Son admin silinemez." });
        }

        if (roleSet.Contains(RoleNames.Coach))
        {
            var affected = await _db.Classes.Where(c => c.CoachId == id).ToListAsync(ct);
            if (affected.Count > 0)
            {
                foreach (var c in affected) c.CoachId = null;
                await _db.SaveChangesAsync(ct);
            }
        }

        var res = await _userManager.DeleteAsync(user);
        if (!res.Succeeded)
            return BadRequest(new { error = string.Join("; ", res.Errors.Select(e => e.Description)) });

        return NoContent();
    }
}
