using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Models;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public class ClassesController (IHttpClientFactory _httpClientFactory,IConfiguration _config) : Controller
{

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient();

        var token = HttpContext.Session.GetString("jwtToken");
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        var response = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/class");

        if (!response.IsSuccessStatusCode)
            return View(new List<ClassViewModel>());

        var json = await response.Content.ReadAsStringAsync();
        var list = JsonSerializer.Deserialize<List<ClassViewModel>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(ClassViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.CreatedAt = DateTime.UtcNow;

        var client = _httpClientFactory.CreateClient();

        var token = HttpContext.Session.GetString("jwtToken");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await client.PostAsJsonAsync($"{_config["ApiBaseUrl"]}/api/class", model);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Sınıf oluşturulamadı.");
            return View(model);
        }

        return RedirectToAction("Index");
    }
}
