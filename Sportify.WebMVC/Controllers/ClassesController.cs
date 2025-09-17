using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public sealed class ClassesController : BaseController
{
    private const string ResourcePath = "/api/Class";

    public ClassesController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    public Task<IActionResult> Index() =>
        GetList<ClassViewModel>(ResourcePath);

    public IActionResult Create() => View(new ClassViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClassViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "Sınıf adı zorunludur.");
            return View(model);
        }

        var payload = new { name = model.Name };
        var res = await Api.PostAsJsonAsync("/api/Class", payload);

        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = $"Kaydedilemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
            return View(model);
        }

        TempData["Success"] = "Sınıf eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public Task<IActionResult> Edit(int id) =>
        GetOne<ClassViewModel>($"{ResourcePath}/{id}");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(int id, ClassViewModel model) =>
        PutJson($"{ResourcePath}/{id}", model, nameof(Index));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id) =>
        DeleteItem($"{ResourcePath}/{id}", nameof(Index));
}
