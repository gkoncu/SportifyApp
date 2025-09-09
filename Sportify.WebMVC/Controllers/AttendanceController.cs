using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin,teacher")]
public sealed class AttendanceController : BaseController
{
    public AttendanceController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    public async Task<IActionResult> Index()
    {
        // TODO: teacher ise sadece kendi sınıflarını çek
        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("api/Class") ?? new();
        return View(classes);
    }

    public async Task<IActionResult> Today(int classId)
    {
        if (classId <= 0) return BadRequest("classId gerekli.");

        var list = await Api.GetFromJsonAsync<List<AttendanceItemViewModel>>(
            $"api/Attendance/by-class/{classId}/today");

        ViewBag.ClassId = classId;
        ViewBag.DateUtc = DateTime.UtcNow.Date;

        return View(list ?? new());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Mark(AttendanceMarkPostModel model)
    {
        if (model.ClassId <= 0)
        {
            TempData["Error"] = "classId gerekli.";
            return RedirectToAction(nameof(Index));
        }

        model.DateUtc ??= DateTime.UtcNow.Date;

        var res = await Api.PostAsJsonAsync("api/Attendance/mark", model);
        if (!res.IsSuccessStatusCode)
            TempData["Error"] = $"Yoklama kaydedilemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
        else
            TempData["Success"] = "Yoklama kaydedildi.";

        return RedirectToAction(nameof(Today), new { classId = model.ClassId });
    }
}
