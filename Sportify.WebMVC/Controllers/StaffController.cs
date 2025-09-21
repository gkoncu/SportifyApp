using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize]
public sealed class StaffController(IHttpClientFactory http, ILogger<StaffController> logger)
    : BaseController(http, logger)
{
    private const string AccountsPath = "/api/Accounts";
    private const string ClassesPath = "/api/Class";

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var coaches = await Api.GetFromJsonAsync<List<AccountListItemVm>>($"{AccountsPath}?role={RoleNames.Coach}", ct)
                      ?? new List<AccountListItemVm>();
        return View(coaches);
    }

    [HttpGet]
    public async Task<IActionResult> Coach(Guid id, CancellationToken ct)
    {
        var account = await Api.GetFromJsonAsync<AccountDetailVm>($"{AccountsPath}/{id}", ct);
        if (account is null) return NotFound();

        var classes = await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>($"{ClassesPath}/by-coach/{id}", ct)
                      ?? new List<DashboardClassListItemVm>();

        var unassigned = User.IsInRole(RoleNames.Admin)
            ? (await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>($"{ClassesPath}/unassigned", ct)
                ?? new List<DashboardClassListItemVm>())
            : new List<DashboardClassListItemVm>();

        return View(new CoachDetailPageVm
        {
            Coach = account,
            Classes = classes,
            Unassigned = unassigned
        });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> AssignClassToCoach(Guid id, int classId, CancellationToken ct)
    {
        var resp = await Api.PutAsJsonAsync($"/api/Class/{classId}/coach", new { coachId = id }, ct);
        if (!resp.IsSuccessStatusCode) return BadRequest();
        return RedirectToAction(nameof(Coach), new { id });
    }
}

public sealed class AccountListItemVm
{
    public Guid Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public string? PhotoUrl { get; set; }
}

public sealed class AccountDetailVm : AccountListItemVm { }

public sealed class CoachDetailPageVm
{
    public AccountDetailVm Coach { get; set; } = new();
    public List<DashboardClassListItemVm> Classes { get; set; } = new();
    public List<DashboardClassListItemVm> Unassigned { get; set; } = new();
}

