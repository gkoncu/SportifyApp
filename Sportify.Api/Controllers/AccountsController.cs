using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Account;
using Sportify.Api.Identity;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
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

    public AccountsController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, AppDbContext db)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _db = db;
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

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccountDetailDto>> GetById(Guid id)
    {
        var u = await _userManager.FindByIdAsync(id.ToString());
        if (u is null) return NotFound();

        var dto = new AccountDetailDto
        {
            Id = u.Id,
            Username = u.UserName ?? "",
            Email = u.Email ?? "",
            PhoneNumber = u.PhoneNumber,
            PhotoUrl = null
        };
        return Ok(dto);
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
