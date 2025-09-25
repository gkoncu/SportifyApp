using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Services;

namespace Sportify.WebMVC.Controllers;

[Authorize]
public sealed class DashboardController(IHttpClientFactory http, ILogger<DashboardController> logger)
    : BaseController(http, logger)
{
    private const string ClassesPath = "/api/Class";
    private const string AnnPath = "/api/Announcement";

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(CookieService.GetToken(HttpContext)))
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index), "Dashboard") });

        var classes = await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>(ClassesPath, ct)
                      ?? new List<DashboardClassListItemVm>();

        var announcements = await Api.GetFromJsonAsync<List<AnnouncementViewModel>>(AnnPath, ct)
                            ?? new List<AnnouncementViewModel>();

        var vm = new DashboardIndexVm
        {
            Kpis = new DashboardKpiVm
            {
                ActiveClasses = classes.Count,
                ActiveStudents = classes.Sum(c => c.StudentCount),
                ActiveAnnouncements = announcements.Count
            },
            Classes = classes,
            Announcements = announcements
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToList()
        };

        return View(vm);
    }
}
