using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class MatchController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;

        public MatchController(IHttpClientFactory http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var client = _http.CreateClient("AuthorizedClient");
            var items = await client.GetFromJsonAsync<List<MatchViewModel>>(
                $"{_config["ApiBaseUrl"]}/api/match");
            return View(items);
        }

        public IActionResult Create() =>
            View(new MatchViewModel { MatchDate = DateTime.Today, Score = "" });

        [HttpPost]
        public async Task<IActionResult> Create(MatchViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var client = _http.CreateClient("AuthorizedClient");
            var res = await client.PostAsJsonAsync(
                $"{_config["ApiBaseUrl"]}/api/match", vm);
            return res.IsSuccessStatusCode
                ? RedirectToAction(nameof(Index))
                : View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            var vm = await client.GetFromJsonAsync<MatchViewModel>(
                $"{_config["ApiBaseUrl"]}/api/match/{id}");
            if (vm is null) return NotFound();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MatchViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var client = _http.CreateClient("AuthorizedClient");
            var res = await client.PutAsJsonAsync(
                $"{_config["ApiBaseUrl"]}/api/match/{id}", vm);
            return res.IsSuccessStatusCode
                ? RedirectToAction(nameof(Index))
                : View(vm);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/match/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
