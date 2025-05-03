using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class NutritionPlanController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public NutritionPlanController(IHttpClientFactory httpFactory, IConfiguration config)
        {
            _httpFactory = httpFactory;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpFactory.CreateClient("AuthorizedClient");
            var list = await client.GetFromJsonAsync<List<NutritionPlanViewModel>>(
                $"{_config["ApiBaseUrl"]}/api/nutritionplan");
            return View(list);
        }

        public IActionResult Create()
        {
            return View(new NutritionPlanUploadViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(NutritionPlanUploadViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var client = _httpFactory.CreateClient("AuthorizedClient");
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(vm.Team), "Team");
            content.Add(new StringContent(vm.StartDate.ToString("o")), "StartDate");
            content.Add(new StringContent(vm.EndDate.ToString("o")), "EndDate");

            var streamContent = new StreamContent(vm.PdfFile.OpenReadStream());
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.PdfFile.ContentType);
            content.Add(streamContent, "PdfFile", vm.PdfFile.FileName);

            var response = await client.PostAsync(
                $"{_config["ApiBaseUrl"]}/api/nutritionplan",
                content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Plan yükleme sırasında bir hata oluştu.");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpFactory.CreateClient("AuthorizedClient");
            var dto = await client.GetFromJsonAsync<NutritionPlanViewModel>(
                $"{_config["ApiBaseUrl"]}/api/nutritionplan/{id}");
            if (dto is null) return NotFound();

            var vm = new NutritionPlanUploadViewModel
            {
                Id = dto.Id,
                Team = dto.Team,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                ExistingFilePath = dto.FilePath,
                ExistingFileName = Path.GetFileName(dto.FilePath)
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, NutritionPlanUploadViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var client = _httpFactory.CreateClient("AuthorizedClient");
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(vm.Team), "Team");
            content.Add(new StringContent(vm.StartDate.ToString("o")), "StartDate");
            content.Add(new StringContent(vm.EndDate.ToString("o")), "EndDate");

            var streamContent = new StreamContent(vm.PdfFile.OpenReadStream());
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.PdfFile.ContentType);
            content.Add(streamContent, "PdfFile", vm.PdfFile.FileName);

            var request = new HttpRequestMessage(HttpMethod.Put,
                $"{_config["ApiBaseUrl"]}/api/nutritionplan/{id}")
            {
                Content = content
            };

            var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Plan güncelleme sırasında bir hata oluştu.");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpFactory.CreateClient("AuthorizedClient");
            await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/nutritionplan/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
