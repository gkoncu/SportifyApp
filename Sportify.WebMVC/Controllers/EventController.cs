using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class EventController(IHttpClientFactory _http, IConfiguration _config) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var client = _http.CreateClient("AuthorizedClient");
            var events = await client.GetFromJsonAsync<List<EventViewModel>>(
                $"{_config["ApiBaseUrl"]}/api/event");
            return View(events);
        }

        public IActionResult Create() => View(new EventViewModel { EventDate = DateTime.Today });

        [HttpPost]
        public async Task<IActionResult> Create(EventViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var client = _http.CreateClient("AuthorizedClient");
            var res = await client.PostAsJsonAsync($"{_config["ApiBaseUrl"]}/api/event", vm);
            return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            var vm = await client.GetFromJsonAsync<EventViewModel>($"{_config["ApiBaseUrl"]}/api/event/{id}");
            return vm is null ? NotFound() : View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EventViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var client = _http.CreateClient("AuthorizedClient");
            var res = await client.PutAsJsonAsync($"{_config["ApiBaseUrl"]}/api/event/{id}", vm);
            return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : View(vm);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/event/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
