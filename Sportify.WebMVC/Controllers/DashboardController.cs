using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using System.Security.Claims;

namespace Sportify.WebMVC.Controllers;

[Authorize]
public sealed class DashboardController(IHttpClientFactory http, ILogger<DashboardController> logger)
    : BaseController(http, logger)
{
    private const string UserPath = "/api/User/profile";
    private const string ClassPath = "/api/Class";
    private const string AnnouncementPath = "/api/Announcement";

    public async Task<IActionResult> Index()
    {
        var profile = await Api.GetFromJsonAsync<UserProfileVm>(UserPath);
        var role = profile?.Role?.ToLowerInvariant();
        var isCoach = role == "coach";
        var myGuid = TryGetGuid(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var allClasses = await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>(ClassPath) ?? new();


        List<DashboardClassListItemVm> visibleClasses = allClasses;
        if (isCoach && myGuid is Guid coachId)
        {
            var myIds = new List<int>();
            foreach (var c in allClasses)
            {
                var detail = await Api.GetFromJsonAsync<ClassViewModel>($"{ClassPath}/{c.Id}");
                if (detail?.CoachId == coachId)
                    myIds.Add(c.Id);
            }
            visibleClasses = allClasses.Where(c => myIds.Contains(c.Id)).ToList();
        }

        var kpis = new DashboardKpiVm
        {
            ActiveClasses = visibleClasses.Count,
            ActiveStudents = visibleClasses.Sum(c => c.StudentCount),
            ActiveAnnouncements = await CountAnnouncementsAsync(visibleClasses.Select(c => c.Id).ToHashSet(), isCoach)
        };

        var announcements = await Api.GetFromJsonAsync<List<AnnouncementViewModel>>(AnnouncementPath) ?? new();
        if (isCoach)
        {
            var classIds = visibleClasses.Select(c => c.Id).ToHashSet();
            announcements = announcements
                .Where(a => a.IsActive && (a.ClassId == null || classIds.Contains(a.ClassId.Value)))
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToList();
        }
        else
        {
            announcements = announcements
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToList();
        }

        var vm = new DashboardIndexVm
        {
            Profile = profile,
            Kpis = kpis,
            ClassesSummary = visibleClasses,
            Announcements = announcements
        };
        return View(vm);
    }

    private static Guid? TryGetGuid(string? s) => Guid.TryParse(s, out var g) ? g : null;

    private async Task<int> CountAnnouncementsAsync(HashSet<int> myClassIds, bool isCoach)
    {
        var list = await Api.GetFromJsonAsync<List<AnnouncementViewModel>>(AnnouncementPath) ?? new();
        if (isCoach)
            return list.Count(a => a.IsActive && (a.ClassId == null || myClassIds.Contains(a.ClassId.Value)));
        return list.Count(a => a.IsActive);
    }
}
