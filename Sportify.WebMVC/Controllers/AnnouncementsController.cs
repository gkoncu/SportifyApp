using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AnnouncementsController(IHttpClientFactory _httpClientFactory, IConfiguration _config) : Controller
{

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        var list = await client.GetFromJsonAsync<List<AnnouncementViewModel>>(
            $"{_config["ApiBaseUrl"]}/api/announcement");
        return View(list);
    }

    public IActionResult Create() =>
        View(new AnnouncementViewModel { Date = DateTime.Today });

    [HttpPost]
    public async Task<IActionResult> Create(AnnouncementViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        var res = await client.PostAsJsonAsync(
            $"{_config["ApiBaseUrl"]}/api/announcement", vm);
        if (res.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));
        ModelState.AddModelError("", "Duyuru oluşturulamadı.");
        return View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        var vm = await client.GetFromJsonAsync<AnnouncementViewModel>(
            $"{_config["ApiBaseUrl"]}/api/announcement/{id}");
        if (vm is null) return NotFound();
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, AnnouncementViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        var res = await client.PutAsJsonAsync(
            $"{_config["ApiBaseUrl"]}/api/announcement/{id}", vm);
        if (res.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));
        ModelState.AddModelError("", "Duyuru güncellenemedi.");
        return View(vm);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        var vm = await client.GetFromJsonAsync<AnnouncementViewModel>(
            $"{_config["ApiBaseUrl"]}/api/announcement/{id}");
        if (vm is null) return NotFound();
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/announcement/{id}");
        return RedirectToAction(nameof(Index));
    }
}
