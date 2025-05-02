using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class NutritionPlanController : Controller
{
    private readonly IHttpClientFactory _http;
    private readonly IConfiguration _config;

    public NutritionPlanController(IHttpClientFactory http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<IActionResult> Index()
    {
        var client = _http.CreateClient("AuthorizedClient");
        var list = await client.GetFromJsonAsync<List<NutritionPlanViewModel>>(
            $"{_config["ApiBaseUrl"]}/api/nutritionplan");
        return View(list);
    }

    public IActionResult Create()
        => View(new NutritionPlanViewModel { StartDate = DateTime.Today, EndDate = DateTime.Today, UploadedAt = DateTime.UtcNow });

    [HttpPost]
    public async Task<IActionResult> Create(NutritionPlanViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var client = _http.CreateClient("AuthorizedClient");
        var res = await client.PostAsJsonAsync($"{_config["ApiBaseUrl"]}/api/nutritionplan", vm);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var client = _http.CreateClient("AuthorizedClient");
        var vm = await client.GetFromJsonAsync<NutritionPlanViewModel>($"{_config["ApiBaseUrl"]}/api/nutritionplan/{id}");
        return vm is null ? NotFound() : View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, NutritionPlanViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var client = _http.CreateClient("AuthorizedClient");
        var res = await client.PutAsJsonAsync($"{_config["ApiBaseUrl"]}/api/nutritionplan/{id}", vm);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var client = _http.CreateClient("AuthorizedClient");
        await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/nutritionplan/{id}");
        return RedirectToAction(nameof(Index));
    }
}
