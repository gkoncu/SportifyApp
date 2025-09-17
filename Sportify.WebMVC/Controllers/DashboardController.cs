using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize]
public sealed class DashboardController(IHttpClientFactory http, ILogger<DashboardController> logger)
    : BaseController(http, logger)
{
    private const string UserPath = "/api/User";
    private const string ClassPath = "/api/Class";

    public async Task<IActionResult> Index()
    {
        var profile = await Api.GetFromJsonAsync<UserProfileVm>($"{UserPath}/profile");
        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassPath) ?? new();

        var vm = new DashboardIndexVm
        {
            Profile = profile,
            Classes = classes
        };
        return View(vm);
    }
}
