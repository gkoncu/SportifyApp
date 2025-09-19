using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Attendance;
using Sportify.Shared.Constants;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
public sealed class ClassInfoController(IHttpClientFactory http, ILogger<ClassInfoController> logger)
    : BaseController(http, logger)
{
    private const string ClassPath = "/api/Class";
    private const string UsersByClassPath = "/api/Users/by-class";

    public async Task<IActionResult> Details(int id)
    {
        var cls = await Api.GetFromJsonAsync<ClassViewModel>($"{ClassPath}/{id}");
        if (cls is null) return NotFound();

        var students = await Api.GetFromJsonAsync<List<StudentMiniVm>>($"{UsersByClassPath}/{id}") ?? new();

        var vm = new ClassDetailsVm
        {
            Class = cls,
            Students = students
        };
        return View(vm);
    }
}

public sealed class ClassDetailsVm
{
    public ClassViewModel Class { get; set; } = new();
    public List<StudentMiniVm> Students { get; set; } = new();
}
