using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sportify.Api.DTOs.Account;
using Sportify.Api.Identity;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AccountsController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountsController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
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
}
