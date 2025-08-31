using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public sealed class AnnouncementsController : BaseController
{
    public AnnouncementsController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    public Task<IActionResult> Index() =>
        GetList<AnnouncementViewModel>("api/Announcement");

    public Task<IActionResult> Details(int id) =>
        GetOne<AnnouncementViewModel>($"api/Announcement/{id}");

    public IActionResult Create() => View(new AnnouncementViewModel { IsActive = true });

    [HttpPost]
    public Task<IActionResult> Create(AnnouncementViewModel model) =>
        PostJson("api/Announcement", model, nameof(Index));

    public Task<IActionResult> Edit(int id) =>
        GetOne<AnnouncementViewModel>($"api/Announcement/{id}");

    [HttpPost]
    public Task<IActionResult> Edit(int id, AnnouncementViewModel model) =>
        PutJson($"api/Announcement/{id}", model, nameof(Index));

    [HttpPost]
    public Task<IActionResult> Delete(int id) =>
        DeleteItem($"api/Announcement/{id}", nameof(Index));
}
