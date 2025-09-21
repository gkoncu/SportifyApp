using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class NutritionPlanController(IHttpClientFactory http, ILogger<NutritionPlanController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/NutritionPlan";

    public async Task<IActionResult> Index()
    {
        var list = await Api.GetFromJsonAsync<List<NutritionPlanViewModel>>(ResourcePath);
        return View(list);
    }

    public IActionResult Create() =>
        View(new NutritionPlanUploadViewModel { StartDate = DateTime.Today, EndDate = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NutritionPlanUploadViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(vm.Team), "Team");
        content.Add(new StringContent(vm.StartDate.ToString("o")), "StartDate");
        content.Add(new StringContent(vm.EndDate.ToString("o")), "EndDate");

        var streamContent = new StreamContent(vm.PdfFile.OpenReadStream());
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.PdfFile.ContentType);
        content.Add(streamContent, "PdfFile", vm.PdfFile.FileName);

        var response = await Api.PostAsync(ResourcePath, content);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Plan yükleme sırasında bir hata oluştu.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var dto = await Api.GetFromJsonAsync<NutritionPlanViewModel>($"{ResourcePath}/{id}");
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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NutritionPlanUploadViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(vm.Team), "Team");
        content.Add(new StringContent(vm.StartDate.ToString("o")), "StartDate");
        content.Add(new StringContent(vm.EndDate.ToString("o")), "EndDate");

        var streamContent = new StreamContent(vm.PdfFile.OpenReadStream());
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.PdfFile.ContentType);
        content.Add(streamContent, "PdfFile", vm.PdfFile.FileName);

        var request = new HttpRequestMessage(HttpMethod.Put, $"{ResourcePath}/{id}") { Content = content };
        var response = await Api.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Plan güncelleme sırasında bir hata oluştu.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await Api.DeleteAsync($"{ResourcePath}/{id}");
        return RedirectToAction(nameof(Index));
    }
}
