using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json; // <-- ÖNEMLİ
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public sealed class AnnouncementsController : BaseController
{
    private const string ResourcePath = "api/Announcement";
    private const string ClassesPath = "api/Class";

    public AnnouncementsController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    public async Task<IActionResult> Index(int? classId)
    {
        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesPath) ?? new();
        ViewBag.Classes = classes;
        ViewBag.SelectedClassId = classId;

        var path = (classId is > 0) ? $"{ResourcePath}?classId={classId}" : ResourcePath;
        var list = await Api.GetFromJsonAsync<List<AnnouncementViewModel>>(path) ?? new();
        return View(list);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesPath) ?? new();
        return View(new AnnouncementViewModel { Date = DateTime.UtcNow.Date, IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(AnnouncementViewModel model) =>
        PostJson(ResourcePath, model, nameof(Index));

    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.Classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesPath) ?? new();
        var item = await Api.GetFromJsonAsync<AnnouncementViewModel>($"{ResourcePath}/{id}");
        if (item is null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(int id, AnnouncementViewModel model) =>
        PutJson($"{ResourcePath}/{id}", model, nameof(Index));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id) =>
        DeleteItem($"{ResourcePath}/{id}", nameof(Index));
}
