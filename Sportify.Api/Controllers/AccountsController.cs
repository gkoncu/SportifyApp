using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Account;
using Sportify.Api.Identity;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Auth;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AccountsController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly AppDbContext _db;

    private Guid? MeId => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    private bool IsAdmin => User.IsInRole(RoleNames.Admin);

    public AccountsController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, AppDbContext db)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _db = db;
    }

    [HttpGet("me")]
    public async Task<ActionResult<AccountProfileDto>> Me(CancellationToken ct)
    {
        if (MeId is null) return Unauthorized();
        var u = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == MeId, ct);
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
        if (!IsAdmin && MeId != id) return Forbid();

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
            users = _userManager.Users.ToList();
        }

        var list = users
            .Select(u => new AccountListItemDto
            {
                Id = u.Id,
                Username = u.UserName ?? "",
                Email = u.Email ?? "",
                PhoneNumber = u.PhoneNumber,
                PhotoUrl = null
            })
            .OrderBy(u => u.Username)
            .ToList();

        return Ok(list);
    }

    //[HttpPut("{id:guid}/profile")]
    //[Authorize(Policy = Policies.AdminOrCoach)]
    //public async Task<IActionResult> UpdateProfile(Guid id, [FromBody] UpdateAccountProfileRequest req, CancellationToken ct)
    //{
    //    if (!ModelState.IsValid) return ValidationProblem(ModelState);
    //    if (!IsAdmin && MeId != id) return Forbid();

    //    var u = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
    //    if (u is null) return NotFound();

    //    u.FirstName = req.FirstName;
    //    u.LastName = req.LastName;
    //    if (req.PhoneNumber is not null) u.PhoneNumber = req.PhoneNumber;
    //    if (!string.IsNullOrWhiteSpace(req.PhotoUrl)) u.PhotoUrl = req.PhotoUrl;

    //    var res = await _userManager.UpdateAsync(u);
    //    if (!res.Succeeded) return BadRequest(res.Errors);

    //    return NoContent();
    //}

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
            var nameId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(nameId, out var selfId))
                return Unauthorized();
            targetId = selfId;
        }
        else
        {
            if (!(User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Coach)))
                return Forbid();
        }

        var user = await db.Students
            .Include(u => u.Class)
            .FirstOrDefaultAsync(u => u.Id == targetId.Value, ct);
        if (user is null) return NotFound();

        if (User.IsCoach() && id.HasValue)
        {
            var me = User.GetUserId();
            if (me is null || user.Class == null || user.Class.CoachId != me)
                return Forbid();
        }

        mapper.Map(dto, user);

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var me = User.GetUserId();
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
