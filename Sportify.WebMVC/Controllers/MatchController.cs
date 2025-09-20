using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class MatchController(IHttpClientFactory http, ILogger<MatchController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Match";

    public async Task<IActionResult> Index()
    {
        var items = await Api.GetFromJsonAsync<List<MatchViewModel>>(ResourcePath);
        return View(items);
    }

    public IActionResult Create() => View(new MatchViewModel { MatchDate = DateTime.Today, Score = "" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MatchViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var res = await Api.PostAsJsonAsync(ResourcePath, vm);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vm = await Api.GetFromJsonAsync<MatchViewModel>($"{ResourcePath}/{id}");
        if (vm is null) return NotFound();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MatchViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var res = await Api.PutAsJsonAsync($"{ResourcePath}/{id}", vm);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await Api.DeleteAsync($"{ResourcePath}/{id}");
        return RedirectToAction(nameof(Index));
    }
}
