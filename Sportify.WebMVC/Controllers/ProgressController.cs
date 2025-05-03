using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class ProgressController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;

        public ProgressController(IHttpClientFactory http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var client = _http.CreateClient("AuthorizedClient");
            var progresses = await client.GetFromJsonAsync<List<ProgressViewModel>>(
                $"{_config["ApiBaseUrl"]}/api/progress");

            return View(progresses);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new ProgressCreateEditViewModel
            {
                Date = DateTime.Today
            };
            await PopulateStudents(vm);
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProgressCreateEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateStudents(vm);
                return View(vm);
            }

            var client = _http.CreateClient("AuthorizedClient");
            var toCreate = new
            {
                userId = vm.UserId,
                date = vm.Date,
                heightCm = vm.HeightCm,
                weightKg = vm.WeightKg,
                bmi = vm.Bmi,
                wingspanCm = vm.WingspanCm,
                jumpHorizontalCm = vm.JumpHorizontalCm,
                jumpVerticalCm = vm.JumpVerticalCm,
                sitReachCm = vm.SitReachCm,
                speed20mSec = vm.Speed20mSec
            };

            var res = await client.PostAsJsonAsync(
                $"{_config["ApiBaseUrl"]}/api/progress",
                toCreate);

            return res.IsSuccessStatusCode
                ? RedirectToAction(nameof(Index))
                : BadRequest();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            var dto = await client.GetFromJsonAsync<ProgressViewModel>(
                $"{_config["ApiBaseUrl"]}/api/progress/{id}");

            if (dto is null) return NotFound();

            var vm = new ProgressCreateEditViewModel
            {
                Id = dto.Id,
                UserId = dto.UserId,
                Date = dto.Date,
                HeightCm = dto.HeightCm,
                WeightKg = dto.WeightKg,
                Bmi = dto.Bmi,
                WingspanCm = dto.WingspanCm,
                JumpHorizontalCm = dto.JumpHorizontalCm,
                JumpVerticalCm = dto.JumpVerticalCm,
                SitReachCm = dto.SitReachCm,
                Speed20mSec = dto.Speed20mSec
            };
            await PopulateStudents(vm);
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ProgressCreateEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateStudents(vm);
                return View(vm);
            }

            var client = _http.CreateClient("AuthorizedClient");
            var toUpdate = new
            {
                id = vm.Id,
                userId = vm.UserId,
                date = vm.Date,
                heightCm = vm.HeightCm,
                weightKg = vm.WeightKg,
                bmi = vm.Bmi,
                wingspanCm = vm.WingspanCm,
                jumpHorizontalCm = vm.JumpHorizontalCm,
                jumpVerticalCm = vm.JumpVerticalCm,
                sitReachCm = vm.SitReachCm,
                speed20mSec = vm.Speed20mSec
            };

            var res = await client.PutAsJsonAsync(
                $"{_config["ApiBaseUrl"]}/api/progress/{id}",
                toUpdate);

            return res.IsSuccessStatusCode
                ? RedirectToAction(nameof(Index))
                : BadRequest();
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/progress/{id}");
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateStudents(ProgressCreateEditViewModel vm)
        {
            var client = _http.CreateClient("AuthorizedClient");
            var students = await client.GetFromJsonAsync<List<UserSelectionItem>>(
                $"{_config["ApiBaseUrl"]}/api/user/students");
            vm.Students = students
                .Select(u => new SelectListItem(u.FullName, u.Id.ToString()))
                .ToList();
        }
    }
}
