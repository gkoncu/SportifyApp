using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class DocumentController(IHttpClientFactory http, ILogger<DocumentController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Document";

    public async Task<IActionResult> Index()
    {
        var docs = await Api.GetFromJsonAsync<List<DocumentViewModel>>(ResourcePath) ?? new();
        return View(docs);
    }

    public IActionResult Create() => View(new DocumentUploadViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DocumentUploadViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        if (vm.File is null || vm.File.Length == 0)
        {
            ModelState.AddModelError(nameof(vm.File), "Dosya seçiniz.");
            return View(vm);
        }

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(vm.UserId.ToString()), "UserId");

        var streamContent = new StreamContent(vm.File.OpenReadStream());
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.File.ContentType);
        content.Add(streamContent, "File", vm.File.FileName);

        var response = await Api.PostAsync($"{ResourcePath}/upload", content);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Dosya yükleme başarısız.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var doc = await Api.GetFromJsonAsync<DocumentViewModel>($"{ResourcePath}/{id}");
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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DocumentUploadViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        if (vm.File is null || vm.File.Length == 0)
        {
            ModelState.AddModelError(nameof(vm.File), "Dosya seçiniz.");
            return View(vm);
        }

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(vm.UserId.ToString()), "UserId");

        var streamContent = new StreamContent(vm.File.OpenReadStream());
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.File.ContentType);
        content.Add(streamContent, "File", vm.File.FileName);

        var request = new HttpRequestMessage(HttpMethod.Put, $"{ResourcePath}/{id}") { Content = content };
        var response = await Api.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Dosya güncelleme başarısız.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await Api.DeleteAsync($"{ResourcePath}/{id}");
        if (!res.IsSuccessStatusCode)
            TempData["Error"] = $"Silme başarısız: {(int)res.StatusCode} {res.ReasonPhrase}";
        return RedirectToAction(nameof(Index));
    }
}
