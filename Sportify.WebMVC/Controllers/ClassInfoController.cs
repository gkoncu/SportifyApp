using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.Infrastructure.Auth;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class ClassInfoController(IHttpClientFactory http, ILogger<ClassInfoController> logger)
    : BaseController(http, logger)
{
    private const string ClassesPath = "/api/Class";
    private const string UsersByClassPath = "/api/Users/by-class";

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var cls = await Api.GetFromJsonAsync<ClassViewModel>($"{ClassesPath}/{id}", ct);
        if (cls is null) return NotFound();

        var students = await Api.GetFromJsonAsync<List<StudentMiniVm>>($"{UsersByClassPath}/{id}", ct)
                       ?? new List<StudentMiniVm>();

        var vm = new ClassDetailsVm { Class = cls, Students = students };
        return View(vm);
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
