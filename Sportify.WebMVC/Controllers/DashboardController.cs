using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize]
public sealed class DashboardController : BaseController
{
    public DashboardController(IHttpClientFactory http) : base(http) { }

    public async Task<IActionResult> Index()
    {
        var profile = await Api.GetFromJsonAsync<UserProfileVm>("/api/User/profile");

        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class") ?? new();

        var vm = new DashboardIndexVm
        {
            Profile = profile,
            Classes = classes
        };

        return View(vm);
    }
}
