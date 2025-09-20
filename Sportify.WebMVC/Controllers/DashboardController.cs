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
    private const string ClassesPath = "/api/Class";
    private const string AnnPath = "/api/Announcement";

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var classes = await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>(ClassesPath, ct)
                      ?? new List<DashboardClassListItemVm>();

        var announcements = await Api.GetFromJsonAsync<List<DashboardAnnouncementItemVm>>(AnnPath, ct)
                            ?? new List<DashboardAnnouncementItemVm>();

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
