using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using System.Security.Claims;

namespace Sportify.WebMVC.Controllers;

[Authorize]
public sealed class DocumentController(IHttpClientFactory http, ILogger<DocumentController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Document";

    private int? CurrentUserIdInt
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            return int.TryParse(raw, out var id) ? id : (int?)null;
        }
    }

    // /Document?studentId=123
    public async Task<IActionResult> Index(int? studentId)
    {
        if (!studentId.HasValue && User.IsInRole("Student") && CurrentUserIdInt.HasValue)
            studentId = CurrentUserIdInt.Value;

        var url = ResourcePath + (studentId.HasValue ? $"?studentId={studentId.Value}" : "");
        var docs = await Api.GetFromJsonAsync<List<DocumentViewModel>>(url) ?? new();

        ViewBag.StudentId = studentId;
        return View(docs);
    }

    // /Document/Create?studentId=123
    public IActionResult Create(int? studentId)
    {
        var vm = new DocumentUploadViewModel();

        if (!studentId.HasValue && User.IsInRole("Student") && CurrentUserIdInt.HasValue)
            studentId = CurrentUserIdInt.Value;

        if (studentId.HasValue)
            vm.UserId = studentId.Value;

        return View(vm);
    }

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
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.File.ContentType ?? "application/octet-stream");
        content.Add(streamContent, "File", vm.File.FileName);

        var response = await Api.PostAsync($"{ResourcePath}/upload", content);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Dosya yükleme başarısız.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index), new { studentId = vm.UserId });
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
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.File.ContentType ?? "application/octet-stream");
        content.Add(streamContent, "File", vm.File.FileName);

        var request = new HttpRequestMessage(HttpMethod.Put, $"{ResourcePath}/{id}") { Content = content };
        var response = await Api.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Dosya güncelleme başarısız.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index), new { studentId = vm.UserId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int? studentId)
    {
        var res = await Api.DeleteAsync($"{ResourcePath}/{id}");
        if (!res.IsSuccessStatusCode)
            TempData["Error"] = $"Silme başarısız: {(int)res.StatusCode} {res.ReasonPhrase}";

        return RedirectToAction(nameof(Index), new { studentId });
    }
}
