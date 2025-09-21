using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class ClassInfoController(IHttpClientFactory http, ILogger<ClassInfoController> logger)
    : BaseController(http, logger)
{
    private const string ClassesPath = "/api/Class";
    private const string UsersByClassPath = "/api/Users/by-class";
    private const string AccountsPath = "/api/Accounts";

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var cls = await Api.GetFromJsonAsync<ClassViewModel>($"{ClassesPath}/{id}", ct);
        if (cls is null) return NotFound();

        var students = await Api.GetFromJsonAsync<List<StudentMiniVm>>($"{UsersByClassPath}/{id}", ct)
                       ?? new List<StudentMiniVm>();

        var vm = new ClassDetailsVm { Class = cls, Students = students };
        return View(vm);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> AssignCoach(int id, CancellationToken ct)
    {
        var cls = await Api.GetFromJsonAsync<ClassViewModel>($"{ClassesPath}/{id}", ct);
        if (cls is null) return NotFound();

        var coaches = await Api.GetFromJsonAsync<List<AccountListItemVm>>($"{AccountsPath}?role={RoleNames.Coach}", ct)
                      ?? new List<AccountListItemVm>();

        return View(new AssignCoachVm
        {
            ClassId = id,
            CurrentCoachId = cls.CoachId,
            Coaches = coaches
        });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> AssignCoach(AssignCoachVm vm, CancellationToken ct)
    {
        var resp = await Api.PutAsJsonAsync($"{ClassesPath}/{vm.ClassId}/coach", new { coachId = vm.SelectedCoachId }, ct);
        if (!resp.IsSuccessStatusCode) return BadRequest();

        return RedirectToAction(nameof(Details), new { id = vm.ClassId });
    }
}

public sealed class ClassDetailsVm
{
    public ClassViewModel Class { get; set; } = new();
    public List<StudentMiniVm> Students { get; set; } = new();
}

public sealed class StudentMiniVm
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "(Ad belirtilmemiş)";
    public string? Email { get; set; }
}

public sealed class AssignCoachVm
{
    public int ClassId { get; set; }
    public Guid? CurrentCoachId { get; set; }
    public Guid? SelectedCoachId { get; set; }
    public List<AccountListItemVm> Coaches { get; set; } = new();
}

public sealed class AccountListItemVm
{
    public Guid Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
}
