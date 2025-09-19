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
    private const string UserProfilePath = "/api/User/profile";
    private const string StudentsPath = "/api/User/students";
    private const string ClassesPath = "/api/Class";
    private const string AnnPath = "/api/Announcement";

    public async Task<IActionResult> Index()
    {
        var profile = await SafeGet<UserProfileVm>(UserProfilePath);
        var role = profile?.Role?.ToLowerInvariant() ?? "";
        var isCoach = role == "coach";
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid.TryParse(userIdClaim, out var myGuid);

        var allClasses = await SafeGet<List<DashboardClassListItemVm>>(ClassesPath) ?? new();

        List<DashboardClassListItemVm> visibleClasses = allClasses;
        if (isCoach && myGuid != Guid.Empty && allClasses.Count > 0)
        {
            var myIds = new HashSet<int>();
            foreach (var c in allClasses)
            {
                var detail = await SafeGet<ClassViewModel>($"{ClassesPath}/{c.Id}");
                if (detail?.CoachId == myGuid) myIds.Add(c.Id);
            }
            visibleClasses = allClasses.Where(c => myIds.Contains(c.Id)).ToList();
        }

        var students = await SafeGet<List<object>>(StudentsPath) ?? new();
        var announcements = await SafeGet<List<AnnouncementViewModel>>(AnnPath) ?? new();

        if (isCoach)
        {
            var myClassIds = visibleClasses.Select(x => x.Id).ToHashSet();
            announcements = announcements
                .Where(a => a.IsActive && (a.ClassId == null || myClassIds.Contains(a.ClassId.Value)))
                .ToList();
        }
        else
        {
            announcements = announcements.Where(a => a.IsActive).ToList();
        }

        var vm = new DashboardIndexVm
        {
            Profile = profile,
            Kpis = new DashboardKpiVm
            {
                ActiveStudents = isCoach ? await CountCoachStudentsAsync(visibleClasses) : students.Count,
                ActiveClasses = visibleClasses.Count,
                ActiveAnnouncements = announcements.Count
            },
            Classes = visibleClasses,
            Announcements = announcements
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToList()
        };

        return View(vm);
    }

    // ---- helpers ----
    private async Task<T?> SafeGet<T>(string path)
    {
        try { return await Api.GetFromJsonAsync<T>(path); }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "GET {Path} sırasında hata.", path);
            return default;
        }
    }

    private async Task<int> CountCoachStudentsAsync(List<DashboardClassListItemVm> classes)
    {
        var total = 0;
        foreach (var c in classes)
        {
            var list = await SafeGet<List<object>>($"/api/Users/by-class/{c.Id}");
            total += list?.Count ?? 0;
        }
        return total;
    }
}
