using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Models;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public class AnnouncementsController(IHttpClientFactory httpClientFactory, IConfiguration config) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = httpClientFactory.CreateClient("AuthorizedClient");
        var response = await client.GetAsync($"{config["ApiBaseUrl"]}/api/announcement");

        if (!response.IsSuccessStatusCode)
            return View(new List<AnnouncementViewModel>());

        var json = await response.Content.ReadAsStringAsync();
        var list = JsonSerializer.Deserialize<List<AnnouncementViewModel>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(AnnouncementViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = httpClientFactory.CreateClient("AuthorizedClient");

        var response = await client.PostAsJsonAsync($"{config["ApiBaseUrl"]}/api/announcement", model);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Duyuru eklenemedi.");
            return View(model);
        }

        return RedirectToAction("Index");
    }
}

