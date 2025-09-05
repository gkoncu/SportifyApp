using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public sealed class ClassesController : BaseController
{
    private const string ResourcePath = "api/Class";

    public ClassesController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    public Task<IActionResult> Index() =>
        GetList<ClassViewModel>(ResourcePath);

    public IActionResult Create() => View(new ClassViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(ClassViewModel model) =>
        PostJson(ResourcePath, model, nameof(Index));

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
