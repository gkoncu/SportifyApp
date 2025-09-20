using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Event;
using System.Security.Claims;
using System.Text.Json;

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
        var role = profile?.Role?.Trim() ?? "";
        var isCoach = role.Equals("coach", StringComparison.OrdinalIgnoreCase);

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid.TryParse(userIdClaim, out var myGuid);

        var classes = await SafeGet<List<ClassViewModel>>(ClassesPath) ?? new();

        if (isCoach && myGuid != Guid.Empty && classes.Count > 0)
        {
            classes = await FilterCoachClassesAsync(classes, myGuid);
        }

        var kpis = new DashboardKpiVm
        {
            ActiveClasses = classes.Count,
            ActiveAnnouncements = await CountActiveAnnouncementsAsync(isCoach, classes)
        };

        if (!isCoach)
        {
            var allStudents = await SafeGet<List<object>>(StudentsPath);
            if (allStudents is not null)
                kpis.ActiveStudents = allStudents.Count;
            else
                kpis.ActiveStudents = await CountStudentsByClassesAsync(classes.Select(c => c.Id));
        }
        else
        {
            kpis.ActiveStudents = await CountStudentsByClassesAsync(classes.Select(c => c.Id));
        }

        var announcements = await SafeGet<List<AnnouncementViewModel>>(AnnPath) ?? new();
        announcements = FilterAnnouncementsForScope(announcements, isCoach, classes);

        var classItems = classes.Select(c => new DashboardClassListItemVm
        {
            Id = c.Id,
            Name = c.Name
        }).ToList();

        var vm = new DashboardIndexVm
        {
            Profile = profile,
            Kpis = kpis,
            Classes = classItems,
            Announcements = announcements.OrderByDescending(a => a.Id).Take(5).ToList()
        };

        return View(vm);
    }

    // ----------------- Helpers -----------------

    private async Task<T?> SafeGet<T>(string path)
    {
        try { return await Api.GetFromJsonAsync<T>(path); }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "GET {Path} sırasında hata.", path);
            return default;
        }
    }

    private async Task<List<ClassViewModel>> FilterCoachClassesAsync(List<ClassViewModel> all, Guid coachId)
    {
        var result = new List<ClassViewModel>(capacity: all.Count);
        foreach (var c in all)
        {
            try
            {
                using var resp = await Api.GetAsync($"{ClassesPath}/{c.Id}");
                if (!resp.IsSuccessStatusCode)
                    continue;

                await using var stream = await resp.Content.ReadAsStreamAsync();
                using var doc = await JsonDocument.ParseAsync(stream);

                if (TryGetGuid(doc.RootElement, "coachId", out var guid) ||
                    TryGetGuid(doc.RootElement, "CoachId", out guid))
                {
                    if (guid == coachId) result.Add(c);
                }
                else
                {
                    
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Sınıf detayı okunamadı: {Id}", c.Id);
            }
        }
        return result;
    }

    private async Task<int> CountActiveAnnouncementsAsync(bool isCoach, List<ClassViewModel> classes)
    {
        var list = await SafeGet<List<AnnouncementViewModel>>(AnnPath) ?? new();
        if (!list.Any()) return 0;

        if (!isCoach)
            return list.Count(a => a.IsActive);

        var myIds = classes.Select(x => x.Id).ToHashSet();
        return list.Count(a => a.IsActive && (a.ClassId == null || myIds.Contains(a.ClassId.Value)));
    }

    private List<AnnouncementViewModel> FilterAnnouncementsForScope(
        List<AnnouncementViewModel> list, bool isCoach, List<ClassViewModel> classes)
    {
        if (!isCoach)
            return list.Where(a => a.IsActive).ToList();

        var myIds = classes.Select(x => x.Id).ToHashSet();
        return list
            .Where(a => a.IsActive && (a.ClassId == null || myIds.Contains(a.ClassId.Value)))
            .ToList();
    }

    private async Task<int> CountStudentsByClassesAsync(IEnumerable<int> classIds)
    {
        var total = 0;
        foreach (var id in classIds)
        {
            try
            {
                using var byClassResp = await Api.GetAsync($"/api/Users/by-class/{id}");
                if (byClassResp.IsSuccessStatusCode)
                {
                    await using var st = await byClassResp.Content.ReadAsStreamAsync();
                    using var doc = await JsonDocument.ParseAsync(st);
                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        total += doc.RootElement.GetArrayLength();
                        continue;
                    }
                }

                using var resp = await Api.GetAsync($"{ClassesPath}/{id}");
                if (!resp.IsSuccessStatusCode) continue;

                await using var stream = await resp.Content.ReadAsStreamAsync();
                using var rootDoc = await JsonDocument.ParseAsync(stream);

                var root = rootDoc.RootElement;
                if (root.TryGetProperty("students", out var studentsProp) &&
                    studentsProp.ValueKind == JsonValueKind.Array)
                {
                    total += studentsProp.GetArrayLength();
                }
                else if (root.TryGetProperty("Students", out var studentsProp2) &&
                         studentsProp2.ValueKind == JsonValueKind.Array)
                {
                    total += studentsProp2.GetArrayLength();
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Sınıf öğrenci sayısı okunamadı: {Id}", id);
            }
        }
        return total;
    }

    private static bool TryGetGuid(JsonElement elem, string prop, out Guid guid)
    {
        guid = Guid.Empty;
        if (!elem.TryGetProperty(prop, out var p)) return false;
        var s = p.GetString();
        return Guid.TryParse(s, out guid);
    }
}
