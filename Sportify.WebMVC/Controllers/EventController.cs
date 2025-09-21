using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models.Event;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class EventController(IHttpClientFactory http, ILogger<EventController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Event";

    public async Task<IActionResult> Index()
    {
        var events = await Api.GetFromJsonAsync<List<EventViewModel>>(ResourcePath) ?? new();
        return View(events);
    }

    public IActionResult Create() => View(new EventViewModel { EventDate = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var res = await Api.PostAsJsonAsync(ResourcePath, vm);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vm = await Api.GetFromJsonAsync<EventViewModel>($"{ResourcePath}/{id}");
        return vm is null ? NotFound() : View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var res = await Api.PutAsJsonAsync($"{ResourcePath}/{id}", vm);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await Api.DeleteAsync($"{ResourcePath}/{id}");
        return RedirectToAction(nameof(Index));
    }
}
