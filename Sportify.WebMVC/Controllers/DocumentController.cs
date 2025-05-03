using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class DocumentController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;

        public DocumentController(IHttpClientFactory http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var client = _http.CreateClient("AuthorizedClient");
            var docs = await client.GetFromJsonAsync<List<DocumentViewModel>>(
                $"{_config["ApiBaseUrl"]}/api/document");
            return View(docs);
        }

        public IActionResult Create()
        {
            return View(new DocumentUploadViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(DocumentUploadViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var client = _http.CreateClient("AuthorizedClient");
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(vm.UserId.ToString()), "UserId");
            var streamContent = new StreamContent(vm.File.OpenReadStream());
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.File.ContentType);
            content.Add(streamContent, "File", vm.File.FileName);

            var response = await client.PostAsync(
                $"{_config["ApiBaseUrl"]}/api/document",
                content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Dosya yükleme başarısız.");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            var doc = await client.GetFromJsonAsync<DocumentViewModel>(
                $"{_config["ApiBaseUrl"]}/api/document/{id}");
            if (doc is null) return NotFound();

            var vm = new DocumentUploadViewModel
            {
                Id = doc.Id,
                UserId = doc.UserId,
                ExistingFileName = doc.FileName,
                ExistingFilePath = doc.FilePath
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, DocumentUploadViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var client = _http.CreateClient("AuthorizedClient");
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(vm.UserId.ToString()), "UserId");
            var streamContent = new StreamContent(vm.File.OpenReadStream());
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.File.ContentType);
            content.Add(streamContent, "File", vm.File.FileName);

            var request = new HttpRequestMessage(HttpMethod.Put,
                $"{_config["ApiBaseUrl"]}/api/document/{id}")
            {
                Content = content
            };

            var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Dosya güncelleme başarısız.");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = _http.CreateClient("AuthorizedClient");
            await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/document/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
